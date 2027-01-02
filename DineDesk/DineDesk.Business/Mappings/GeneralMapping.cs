using AutoMapper;
using DineDesk.DTO.AboutDtos;
using DineDesk.DTO.BasketDtos;
using DineDesk.DTO.BookingDtos;
using DineDesk.DTO.CategoryDtos;
using DineDesk.DTO.ContactDtos;
using DineDesk.DTO.DiscountDtos;
using DineDesk.DTO.ExpenseDtos;
using DineDesk.DTO.FeatureDtos;
using DineDesk.DTO.MenuTableDtos;
using DineDesk.DTO.MessageDtos;
using DineDesk.DTO.NotificationDtos;
using DineDesk.DTO.OrderDetailDtos;
using DineDesk.DTO.OrderDtos;
using DineDesk.DTO.ProductDtos;
using DineDesk.DTO.SocialMediaDtos;
using DineDesk.DTO.TestimonialDtos;
using DineDesk.Entity.Entities;

namespace DineDesk.Business.Mappings;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        CreateMap<About, CreateAboutDto>().ReverseMap();
        CreateMap<About, UpdateAboutDto>().ReverseMap();
        CreateMap<About, ResultAboutDto>().ReverseMap();
        CreateMap<About, GetAboutByIdDto>().ReverseMap();

        CreateMap<Booking, CreateBookingDto>().ReverseMap();
        CreateMap<Booking, UpdateBookingDto>().ReverseMap();
        CreateMap<Booking, ResultBookingDto>().ReverseMap();
        CreateMap<Booking, GetBookingByIdDto>().ReverseMap();

        CreateMap<Category, CreateCategoryDto>().ReverseMap();
        CreateMap<Category, UpdateCategoryDto>().ReverseMap();
        CreateMap<Category, ResultCategoryDto>().ReverseMap();
        CreateMap<Category, GetCategoryByIdDto>().ReverseMap();

        CreateMap<Contact, CreateContactDto>().ReverseMap();
        CreateMap<Contact, UpdateContactDto>().ReverseMap();
        CreateMap<Contact, ResultContactDto>().ReverseMap();
        CreateMap<Contact, GetContactByIdDto>().ReverseMap();

        CreateMap<Discount, CreateDiscountDto>().ReverseMap();
        CreateMap<Discount, UpdateDiscountDto>().ReverseMap();
        CreateMap<Discount, ResultDiscountDto>().ReverseMap();
        CreateMap<Discount, GetDiscountByIdDto>().ReverseMap();

        CreateMap<Feature, CreateFeatureDto>().ReverseMap();
        CreateMap<Feature, UpdateFeatureDto>().ReverseMap();
        CreateMap<Feature, ResultFeatureDto>().ReverseMap();
        CreateMap<Feature, GetFeatureByIdDto>().ReverseMap();

        CreateMap<Product, CreateProductDto>().ReverseMap();
        CreateMap<Product, UpdateProductDto>().ReverseMap();
        CreateMap<Product, ResultProductDto>().ReverseMap();
        CreateMap<Product, GetProductByIdDto>().ReverseMap();
        CreateMap<Product, ResultProductWithCategoryDto>().ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name)).ReverseMap();

        CreateMap<SocialMedia, CreateSocialMediaDto>().ReverseMap();
        CreateMap<SocialMedia, UpdateSocialMediaDto>().ReverseMap();
        CreateMap<SocialMedia, ResultSocialMediaDto>().ReverseMap();
        CreateMap<SocialMedia, GetSocialMediaByIdDto>().ReverseMap();

        CreateMap<Testimonial, CreateTestimonialDto>().ReverseMap();
        CreateMap<Testimonial, UpdateTestimonialDto>().ReverseMap();
        CreateMap<Testimonial, ResultTestimonialDto>().ReverseMap();
        CreateMap<Testimonial, GetTestimonialByIdDto>().ReverseMap();

        CreateMap<Order, ResultOrderDto>().ReverseMap();

        CreateMap<OrderDetail, ResultOrderDetailDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));

        CreateMap<Expense, CreateExpenseDto>().ReverseMap();
        CreateMap<Expense, UpdateExpenseDto>().ReverseMap();
        CreateMap<Expense, ResultExpenseDto>().ReverseMap();
        CreateMap<Expense, GetExpenseByIdDto>().ReverseMap();

        CreateMap<Basket, CreateBasketDto>().ReverseMap();
        CreateMap<Basket, ResultBasketDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Product.ImageUrl));

        CreateMap<Notification, CreateNotificationDto>().ReverseMap();
        CreateMap<Notification, UpdateNotificationDto>().ReverseMap();
        CreateMap<Notification, ResultNotificationDto>().ReverseMap();
        CreateMap<Notification, GetNotificationByIdDto>().ReverseMap();

        CreateMap<MenuTable, CreateMenuTableDto>().ReverseMap();
        CreateMap<MenuTable, UpdateMenuTableDto>().ReverseMap();
        CreateMap<MenuTable, ResultMenuTableDto>().ReverseMap();
        CreateMap<MenuTable, GetMenuTableByIdDto>().ReverseMap();

        CreateMap<Message, CreateMessageDto>().ReverseMap();
        CreateMap<Message, ResultMessageDto>().ReverseMap();
    }
}
