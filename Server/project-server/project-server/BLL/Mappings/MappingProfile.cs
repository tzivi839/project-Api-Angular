using AutoMapper;
using project_server.Models;
using project_server.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
////הנה הסיכום המושלם למורה ב-2 שורות:
//זהו קובץ AutoMapper Profile שתפקידו לתרגם אובייקטים מורכבים מבסיס הנתונים (Entities) לאובייקטים קלים ונוחים לתצוגה (DTOs). הוא מאפשר לי "להשטיח" נתונים, כמו שליפת שם התורם ישירות לתוך אובייקט המתנה, ולבצע חישובים בזמן אמת כמו ספירת כמות הכרטיסים שנמכרו לכל מתנה.

//טיפ קטן להגשה: אם היא שואלת למה זה טוב, תגידי שזה שומר על אבטחה (לא שולחים את כל השדות של בסיס הנתונים החוצה) ועל סדר בקוד.
namespace project_server.BLL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- 1. מיפוי מתנות (Gifts) ---
            CreateMap<Gift, GiftDto>()
                // הוספת השורה הזו היא הקריטית! מקשרת בין השם ב-DB לשם ב-DTO
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.TicketPrice))

                .ForMember(dest => dest.DonorName,
                           opt => opt.MapFrom(src => src.Donor != null ? src.Donor.Name : "לא ידוע"))
                .ForMember(dest => dest.PurchasersCount,
                           opt => opt.MapFrom(src => src.Orders != null ? src.Orders.Count : 0))
                .ForMember(dest => dest.WinnerName,
                           opt => opt.MapFrom(src => src.WinnerUser != null ? src.WinnerUser.Name : "טרם הוגרל"));
            // מחקי את השורה הקיימת CreateMap<GiftDto, Gift>(); ותחליפי בזו:
            CreateMap<GiftDto, Gift>()
                .ForMember(dest => dest.TicketPrice, opt => opt.MapFrom(src => src.Price));

            // --- 2. מיפוי משתמשים (Users) ---
            CreateMap<User, UserDto>().ReverseMap();

            // --- 3. מיפוי תורמים (Donors) ---
            CreateMap<Donor, DonorDto>()
                .ForMember(dest => dest.GiftNames,
                           opt => opt.MapFrom(src => src.Gifts != null
                               ? src.Gifts.Select(g => g.Name).ToList()
                               : new List<string>()));

            CreateMap<DonorDto, Donor>();

            // --- 4. מיפוי הזמנות (Orders) ---
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : ""))
                .ForMember(dest => dest.GiftName, opt => opt.MapFrom(src => src.Gift != null ? src.Gift.Name : ""))
                // התיקון כאן: שימוש ב-TicketPrice כפי שמופיע ב-SQL שלך
                .ForMember(dest => dest.GiftPrice, opt => opt.MapFrom(src => src.Gift != null ? src.Gift.TicketPrice : 0));

            CreateMap<OrderDto, Order>();

            // --- 5. מיפוי תוצאות הגרלה (Raffle Results) ---
            CreateMap<RaffleResult, RaffleResultDto>()
                .ForMember(dest => dest.GiftName,
                           opt => opt.MapFrom(src => src.Gift != null ? src.Gift.Name : "מתנה לא ידועה"))
                .ForMember(dest => dest.WinnerName,
                           opt => opt.MapFrom(src => src.WinnerUser != null ? src.WinnerUser.Name : "זוכה לא ידוע"))
                .ForMember(dest => dest.WinnerEmail,
                           opt => opt.MapFrom(src => src.WinnerUser != null ? src.WinnerUser.Email : ""))
                .ForMember(dest => dest.RaffleDate, opt => opt.MapFrom(src => src.RaffleDate));

            CreateMap<Order, RaffleResultDto>()
                .ForMember(dest => dest.GiftName,
                           opt => opt.MapFrom(src => src.Gift != null ? src.Gift.Name : ""))
                .ForMember(dest => dest.WinnerName,
                           opt => opt.MapFrom(src => src.User != null ? src.User.Name : ""))
                .ForMember(dest => dest.WinnerEmail,
                           opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
                .ForMember(dest => dest.RaffleDate, opt => opt.MapFrom(src => DateTime.Now));
        }
    }
}