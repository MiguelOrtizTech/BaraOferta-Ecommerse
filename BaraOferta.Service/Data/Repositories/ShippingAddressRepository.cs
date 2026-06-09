using BaraOferta.Shared.Models.DTO.ShippingAddress;
using BaraOferta.Shared.Models;
using BaraOferta.Service.Data.Interfaces;
using AutoMapper;
using BaraOferta.Shared.Wrappers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BaraOferta.Service.Data.Repositories
{
    public class ShippingAddressRepository : RepositoryDelete<ShippingAddress, ShippingAddressDTO, ShippingAddressInsertDTO, ShippingAddressUpdateDTO, ShippingAddressDeleteDTO> , IShippingAddressRepository 
    {
        private readonly IHttpContextAccessor _contextAccessor;
        public ShippingAddressRepository(BaraOfertaDbContext context, IMapper mapper, IHttpContextAccessor contextAccessor) : base(context, mapper)
        {
            _contextAccessor = contextAccessor;
        }

        private string? GetCurrentUserId()
        {
            return _contextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }

        public async Task<PagedResponse<List<ShippingAddressDTO>>> GetAddressesByUserAsync(int pageNumber, int pageSize)
        {
            var totalElements = await _dbSet.CountAsync();

            var currentUserId = GetCurrentUserId();

            var data = await _dbSet
                .AsNoTracking()
                .Where(a => a.UserId == currentUserId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var mappedData = _mapper.Map<List<ShippingAddressDTO>>(data);

            return new PagedResponse<List<ShippingAddressDTO>>(mappedData, pageNumber, pageSize, totalElements);
        }

        public async Task<ResponseAPI<Guid>> GetShippingAddressIdByUser()
        {
            var userId = GetCurrentUserId();
            var shippingId = await _dbSet.FirstOrDefaultAsync(x => x.UserId == userId);
            if(shippingId == null)
            {
                return new ResponseAPI<Guid>("No hay una direccion registrada por el usuario", 200, false);
            }

            return new ResponseAPI<Guid>(shippingId.Id, "Direccion encontrada exitosamente", 200);
        }

        public async Task<ResponseAPI<ShippingAddressDTO>> CreateShippingAddressAsync(ShippingAddressInsertDTO insertDTO)
        {
            var userId = GetCurrentUserId();

            if (insertDTO == null)
            {
                return new ResponseAPI<ShippingAddressDTO>("No se puede procesar su solicitud con datos nulos", 400, false);
            }
            if(userId == null)
            {
                return new ResponseAPI<ShippingAddressDTO>("El usuario no esta loggeado o registrado", 400, false);
            }
            if (insertDTO.MainAddress)
            {
                var existingMainAddress = await _dbSet.FirstOrDefaultAsync(a => a.UserId == userId && a.MainAddress);
                if (existingMainAddress != null)
                {
                    existingMainAddress.MainAddress = false;
                }
            }

            var mappedData = _mapper.Map<ShippingAddress>(insertDTO);
            mappedData.UserId = userId;
            mappedData.IsActive = true;
            try
            {
                await _context.AddAsync(mappedData);
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Console.WriteLine("Errores: " + ex.Message);
            }
            var resultDTO = _mapper.Map<ShippingAddressDTO>(mappedData);


            return new ResponseAPI<ShippingAddressDTO>(resultDTO, "Direccion creada exitosamente", 200);

        }

        public async Task<ResponseAPI<ShippingAddressDTO>> UpdateShippingAddressAsync(Guid Id, ShippingAddressUpdateDTO updateDTO)
        {
            var userId = GetCurrentUserId();

            if (updateDTO == null)
            {
                return new ResponseAPI<ShippingAddressDTO>("No se puede procesar su solicitud con datos nulos", 400, false);
            }

            var dto = await _dbSet.FindAsync(Id);
            if (dto == null)
            {
                return new ResponseAPI<ShippingAddressDTO>("No existe la dirección buscada", 400, false);
            }

            if (dto.UserId != userId)
            {
                return new ResponseAPI<ShippingAddressDTO>("No tiene permiso para modificar esta dirección", 403, false);
            }

            if (updateDTO.MainAddress)
            {
                var existingAddress = await _dbSet
                    .FirstOrDefaultAsync(a => a.UserId == userId && a.MainAddress && a.Id != Id);

                if (existingAddress != null)
                {
                    existingAddress.MainAddress = false;
                }
            }

            _mapper.Map(updateDTO, dto);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<ShippingAddressDTO>(dto);
            return new ResponseAPI<ShippingAddressDTO>(response, "Solicitud actualizada correctamente", 200);
        }

    }
}
