using Application.Interfaces;
using AutoMapper;
using Domain.Dtos;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.FormaDePagoOperation.Command.AddFormaDePago
{
    public class AddFormaDePagoCommandHandler : IRequestHandler<AddFormaDePagoCommand, BaseResponse<FormaDePagoDto>>
    {
        private readonly IRepository<FormaDePago> _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<AddFormaDePagoCommandHandler> _logger;

        public AddFormaDePagoCommandHandler(IRepository<FormaDePago> repository, IMapper mapper, ILogger<AddFormaDePagoCommandHandler> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BaseResponse<FormaDePagoDto>> Handle(AddFormaDePagoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var nombre = NombreFormaDePago.Normalizar(request.FormaDePagoDto.Nombre);
                var mismoNombre = (await _repository.GetAllAsync())
                    .Where(f => NombreFormaDePago.Iguales(f.Nombre, nombre))
                    .ToList();

                // Ya hay una activa con ese nombre: no se crea otra igual.
                if (mismoNombre.Any(f => f.Estado != "IN"))
                    return BaseResponse<FormaDePagoDto>.FailureResponse($"Ya existe una forma de pago con el nombre \"{nombre}\".");

                // Existe pero dada de baja: en vez de crear un duplicado, se REACTIVA la original con
                // los datos nuevos. Así las ventas viejas y las nuevas quedan en la misma forma de
                // pago (los reportes no muestran dos "Transferencia").
                var dadaDeBaja = mismoNombre.OrderByDescending(f => f.Id).FirstOrDefault();
                if (dadaDeBaja != null)
                {
                    dadaDeBaja.Nombre = nombre;
                    dadaDeBaja.EsEfectivo = request.FormaDePagoDto.EsEfectivo;
                    dadaDeBaja.PorcentajeRecargo = request.FormaDePagoDto.PorcentajeRecargo;
                    dadaDeBaja.Estado = "AC";
                    dadaDeBaja.UserBaja = null;
                    dadaDeBaja.FechaBaja = null;
                    dadaDeBaja.UserActualizado = "system";
                    dadaDeBaja.FechaActualizado = DateTime.Now;

                    _repository.Update(dadaDeBaja);
                    await _repository.SaveChangesAsync();

                    return BaseResponse<FormaDePagoDto>.SuccessResponse(
                        _mapper.Map<FormaDePagoDto>(dadaDeBaja),
                        "La forma de pago estaba dada de baja: se volvió a dar de alta.");
                }

                var formaDePago = _mapper.Map<FormaDePago>(request.FormaDePagoDto);
                formaDePago.Nombre = nombre;
                formaDePago.Estado = "AC";
                formaDePago.FechaRegistro = DateTime.Now;

                await _repository.AddAsync(formaDePago);
                await _repository.SaveChangesAsync();

                return BaseResponse<FormaDePagoDto>.SuccessResponse(_mapper.Map<FormaDePagoDto>(formaDePago), "Se agregó la forma de pago correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar forma de pago");
                return BaseResponse<FormaDePagoDto>.FailureResponse("Ocurrió un error al agregar la forma de pago.");
            }
        }
    }
}
