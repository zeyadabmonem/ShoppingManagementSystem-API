using ShoppingSystem.BLL.DTOs.Products;
using ShoppingSystem.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;

namespace ShoppingSystem.BLL.Mapping
{
    public class ProductProfile :Profile
    {
        public ProductProfile()
        {
            CreateMap<CreateProductDTO, Product>();
            CreateMap<UpdateProductDTO, Product>();
            CreateMap<Product, ProductResponseDTO>();
        }
    }
}
