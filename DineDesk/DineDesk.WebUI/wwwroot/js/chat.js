const API_BASE_URL = window.chatConfig.apiBaseUrl;
const CURRENT_USER_ID = window.chatConfig.currentUserId;
const JWT_TOKEN = window.chatConfig.jwtToken;

let allUsers = [];
let onlineUserIds = new Set();
let selectedUserId = null;

const userListContainer = document.getElementById("userListContainer");
const userSearchInput = document.getElementById("userSearchInput");
const chatHeader = document.getElementById("chatHeader");
const emptyChatPlaceholder = document.getElementById("emptyChatPlaceholder");
const messagesContainer = document.getElementById("messagesContainer");
const messageForm = document.getElementById("messageForm");
const messageInput = document.getElementById("messageInput");

const connection = new signalR.HubConnectionBuilder()
    .withUrl(`${API_BASE_URL}/chathub`, {
        accessTokenFactory: () => JWT_TOKEN
    })
    .withAutomaticReconnect()
    .build();

connection.on("OnlineUserList", (userIds) => {
    onlineUserIds = new Set(userIds.map(Number));
    renderUserList();
    updateActiveHeaderStatus();
});

connection.on("UserOnline", (userId) => {
    onlineUserIds.add(Number(userId));
    renderUserList();
    updateActiveHeaderStatus();
});

connection.on("UserOffline", (userId) => {
    onlineUserIds.delete(Number(userId));
    renderUserList();
    updateActiveHeaderStatus();
});

connection.on("ReceiveMessage", (msg) => {
    const isRelatedToOpenChat =
        (msg.senderId === selectedUserId && msg.receiverId === CURRENT_USER_ID) ||
        (msg.senderId === CURRENT_USER_ID && msg.receiverId === selectedUserId);

    if (isRelatedToOpenChat) {
        appendMessageBubble(msg);
        scrollToBottom();

        if (msg.senderId === selectedUserId) {
            connection.invoke("MarkConversationAsRead", selectedUserId).catch(console.error);
        }
    }
});

connection.on("MessagesRead", (readerId) => {
    if (Number(readerId) === selectedUserId) {
        document.querySelectorAll(".read-receipt-icon").forEach(el => {
            el.textContent = "✓✓";
            el.classList.remove("text-indigo-200");
            el.classList.add("text-emerald-300");
        });
    }
});

async function loadUsers() {
    try {
        const response = await fetch(`${API_BASE_URL}/api/Messages/users`, {
            headers: { "Authorization": `Bearer ${JWT_TOKEN}` }
        });
        if (!response.ok) throw new Error("Kullanıcılar alınamadı.");

        allUsers = await response.json();
        renderUserList();
    } catch (err) {
        userListContainer.innerHTML = `<div class="p-4 text-sm text-rose-500 text-center">Kullanıcı listesi yüklenemedi.</div>`;
        console.error(err);
    }
}

function renderUserList() {
    const query = userSearchInput.value.toLowerCase().trim();
    const filtered = allUsers.filter(u =>
        `${u.name} ${u.surname} ${u.username || u.userName}`.toLowerCase().includes(query)
    );

    if (filtered.length === 0) {
        userListContainer.innerHTML = `<div class="p-4 text-sm text-slate-400 text-center">Kullanıcı bulunamadı.</div>`;
        return;
    }

    userListContainer.innerHTML = filtered.map(user => {
        const isOnline = onlineUserIds.has(user.id);
        const isSelected = user.id === selectedUserId;
        const initials = `${(user.name?.[0] || "").toUpperCase()}${(user.surname?.[0] || "").toUpperCase()}`;

        return `
            <button type="button" onclick="selectUser(${user.id})"
                    class="w-full px-4 py-3 flex items-center gap-3 text-left transition-colors cursor-pointer ${isSelected ? "bg-indigo-50/80" : "hover:bg-slate-50"}">
                <div class="relative shrink-0">
                    ${user.imageUrl
                ? `<img src="${user.imageUrl}" class="w-10 h-10 rounded-full object-cover bg-slate-200" />`
                : `<div class="w-10 h-10 rounded-full bg-slate-200 text-slate-700 font-semibold text-xs flex items-center justify-center">${initials}</div>`
            }
                    <span class="absolute bottom-0 right-0 w-2.5 h-2.5 rounded-full border-2 border-white ${isOnline ? "bg-emerald-500" : "bg-slate-300"}"></span>
                </div>
                <div class="min-w-0 flex-1">
                    <p class="text-sm font-medium text-slate-800 truncate">${user.name} ${user.surname}</p>
                    <p class="text-xs text-slate-400 truncate">@${user.username || user.userName}</p>
                </div>
            </button>
        `;
    }).join("");
}

async function selectUser(userId) {
    selectedUserId = userId;
    renderUserList();

    const user = allUsers.find(u => u.id === userId);
    if (!user) return;

    emptyChatPlaceholder.classList.add("hidden");
    chatHeader.classList.remove("hidden");
    messagesContainer.classList.remove("hidden");
    messageForm.classList.remove("hidden");

    document.getElementById("activeUserName").textContent = `${user.name} ${user.surname}`;
    const avatarEl = document.getElementById("activeUserAvatar");
    const initialsEl = document.getElementById("activeUserInitials");

    if (user.imageUrl) {
        avatarEl.src = user.imageUrl;
        avatarEl.classList.remove("hidden");
        initialsEl.classList.add("hidden");
    } else {
        initialsEl.textContent = `${(user.name?.[0] || "").toUpperCase()}${(user.surname?.[0] || "").toUpperCase()}`;
        initialsEl.classList.remove("hidden");
        avatarEl.classList.add("hidden");
    }

    updateActiveHeaderStatus();
    messagesContainer.innerHTML = `<div class="text-center text-xs text-slate-400 py-4">Mesajlar yükleniyor...</div>`;

    try {
        const response = await fetch(`${API_BASE_URL}/api/Messages/history/${userId}`, {
            headers: { "Authorization": `Bearer ${JWT_TOKEN}` }
        });
        if (!response.ok) throw new Error("Mesaj geçmişi alınamadı.");

        const messages = await response.json();
        messagesContainer.innerHTML = "";
        messages.forEach(appendMessageBubble);
        scrollToBottom();

        connection.invoke("MarkConversationAsRead", userId).catch(console.error);
    } catch (err) {
        messagesContainer.innerHTML = `<div class="text-center text-xs text-rose-500 py-4">Mesajlar yüklenirken hata oluştu.</div>`;
        console.error(err);
    }
}

function updateActiveHeaderStatus() {
    if (!selectedUserId) return;
    const isOnline = onlineUserIds.has(selectedUserId);
    const dot = document.getElementById("activeUserStatusDot");
    const text = document.getElementById("activeUserStatusText");

    dot.className = `absolute bottom-0 right-0 w-3 h-3 rounded-full border-2 border-white ${isOnline ? "bg-emerald-500" : "bg-slate-400"}`;
    text.textContent = isOnline ? "Çevrimiçi" : "Çevrimdışı";
    text.className = `text-xs ${isOnline ? "text-emerald-600 font-medium" : "text-slate-400"}`;
}

function appendMessageBubble(msg) {
    const isMine = msg.senderId === CURRENT_USER_ID;
    const timeStr = new Date(msg.sendDate).toLocaleTimeString("tr-TR", { hour: "2-digit", minute: "2-digit" });

    const wrapper = document.createElement("div");
    wrapper.className = `flex ${isMine ? "justify-end" : "justify-start"}`;

    const bubble = document.createElement("div");
    bubble.className = isMine
        ? "max-w-md px-4 py-2.5 rounded-2xl rounded-br-sm bg-indigo-600 text-white shadow-sm"
        : "max-w-md px-4 py-2.5 rounded-2xl rounded-bl-sm bg-white border border-slate-200 text-slate-800 shadow-sm";

    const contentP = document.createElement("p");
    contentP.className = "text-sm whitespace-pre-wrap break-words";
    contentP.textContent = msg.content;

    const metaDiv = document.createElement("div");
    metaDiv.className = `mt-1 flex items-center justify-end gap-1 text-[11px] ${isMine ? "text-indigo-200" : "text-slate-400"}`;
    metaDiv.innerHTML = `<span>${timeStr}</span>` + (isMine
        ? `<span class="read-receipt-icon ${msg.isRead ? "text-emerald-300" : "text-indigo-200"}">${msg.isRead ? "✓✓" : "✓"}</span>`
        : "");

    bubble.appendChild(contentP);
    bubble.appendChild(metaDiv);
    wrapper.appendChild(bubble);
    messagesContainer.appendChild(wrapper);
}

function scrollToBottom() {
    messagesContainer.scrollTop = messagesContainer.scrollHeight;
}

messageForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    const content = messageInput.value.trim();
    if (!content || !selectedUserId) return;

    messageInput.value = "";
    try {
        await connection.invoke("SendMessage", {
            receiverId: selectedUserId,
            content: content
        });
    } catch (err) {
        console.error("Mesaj gönderilemedi:", err);
    }
});

userSearchInput.addEventListener("input", renderUserList);

(async () => {
    await loadUsers();
    try {
        await connection.start();
    } catch (err) {
        console.error("SignalR bağlantı hatası:", err);
    }
})();