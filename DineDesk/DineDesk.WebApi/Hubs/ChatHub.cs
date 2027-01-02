using AutoMapper;
using DineDesk.Business.Abstract;
using DineDesk.DTO.MessageDtos;
using DineDesk.Entity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace DineDesk.WebApi.Hubs
{
    [Authorize]
    public class ChatHub(IMessageService _service, IMapper _mapper) : Hub
    {
        private static readonly ConcurrentDictionary<int, int> OnlineUsers = new();

        public override async Task OnConnectedAsync()
        {
            if(int.TryParse(Context.UserIdentifier, out int userId))
            {
                OnlineUsers.AddOrUpdate(userId, 1, (_, count) => count + 1);
                await Clients.All.SendAsync("UserOnline", userId);
                await Clients.Caller.SendAsync("OnlineUserList", OnlineUsers.Keys.ToList());
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if(int.TryParse(Context.UserIdentifier, out int userId))
            {
                if(OnlineUsers.TryGetValue(userId, out int count))
                {
                    if(count <= 1)
                    {
                        OnlineUsers.TryRemove(userId, out _);
                        await Clients.All.SendAsync("UserOffline", userId);
                    }
                    else
                    {
                        OnlineUsers[userId] = count - 1;
                    }
                } 
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(CreateMessageDto dto)
        {
            if (!string.IsNullOrWhiteSpace(dto.Content)) return;
            if (!int.TryParse(Context.UserIdentifier, out int senderId)) return;

            var message = _mapper.Map<Message>(dto);
            message.SenderId = senderId;
            message.Content = dto.Content;
            message.SendDate = DateTime.UtcNow;
            message.IsRead = false;

            var result = await _service.CreateAsync(message);
            if (!result.IsSuccessful) return;

            var resultDto = _mapper.Map<ResultMessageDto>(message);

            await Clients.User(dto.ReceiverId.ToString()).SendAsync("ReceiveMessage", resultDto);

            if(dto.ReceiverId != senderId)
            {
                await Clients.Caller.SendAsync("ReceiveMessage", resultDto);
            }
        }

        public async Task MarkConversationAsRead(int senderId)
        {
            if (!int.TryParse(Context.UserIdentifier, out int receiverId)) return;
            await _service.MarkAsReadAsync(senderId, receiverId);
            await Clients.User(senderId.ToString()).SendAsync("MessagesRead", receiverId);
        }
    }
}
