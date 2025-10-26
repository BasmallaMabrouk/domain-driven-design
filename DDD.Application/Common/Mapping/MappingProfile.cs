using AutoMapper;
using DDD.Application.Features.Categories.Commands.CreateCategory;
using DDD.Application.Features.Categories.Commands.UpdateCategory;
using DDD.Application.Features.Categories.DTOs;
using DDD.Application.Features.Products.Commands.CreateProduct;
using DDD.Application.Features.Products.Commands.UpdateProduct;
using DDD.Application.Features.Products.DTOs;
using DDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.Application.Common.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductCommand, Product>();
            CreateMap<UpdateProductCommand, Product>();

            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryCommand, Category>();
            CreateMap<UpdateCategoryCommand, Category>();

        }
    }
}
