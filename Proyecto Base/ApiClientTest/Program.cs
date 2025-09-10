using System;
using ApiClientLibrary.Services;
using ApiClientLibrary.Models;

F1_ConfiguracionInicial servicio = new F1_ConfiguracionInicial();
/*var response = await servicio.RegistrarEstadoSID(
    new ApiClientLibrary.Models.EstadoSIDDTO
    {
        Estado = "EN_ESPERA"
    }
);
Console.WriteLine(response);

var response = await servicio.RegistrarNormaSID(new ApiClientLibrary.Models.NormaDTO
{
    Id = string.Empty,
    Clave = "NMX-J-486-ANCE-2022",
    Nombre = "CONDUCTORES Y MULTICONDUCTORES",
    Edicion = "ENERGÍA PARA BAJA TENSIÓN CON AISLAMIENTOS Y CUBIERTAS",
    Estatus = "VIGENTE",
    EsCFE = true,
    FechaRegistro = DateTime.Now
});
Console.WriteLine(response);

var response = await servicio.RegistrarInstrumentoDTO(new ApiClientLibrary.Models.InstrumentoDTO
{
    id = string.Empty,
    nombre = "Vernier V-300",
    numeroSerie = "567",
    fechaCalibracion = DateTime.Parse("2025-09-09T17:33:26.02Z"),
    fechaVencimientoCalibracion = DateTime.Parse("2025-09-09T17:33:26.02Z"),
    urlArchivo = "https://www.ingenieria.unam.mx/labmediciones/pdf/MADO-01_V2.pdf",
    mD5 = string.Empty,
    estatus = "VIGENTE",
    fechaRegistro = DateTime.Now
});
Console.WriteLine(response);

var response = await servicio.RegistrarPrototipoDTO(new ApiClientLibrary.Models.PrototipoDTO
{
    id = string.Empty,
    numero = "1CFLATINCX-02",
    fechaEmision = DateTime.Parse("2025-09-09T17:49:18.814Z"),
    fechaVencimiento = DateTime.Parse("2027-09-09T17:49:18.814Z"),
    urlArchivo = "https://www.ingenieria.unam.mx/labmediciones/pdf/MADO-01_V2.pdf",
    mD5 = string.Empty,
    estatus = "VIGENTE",
    fechaRegistro = DateTime.Now
});
Console.WriteLine(response);

var response = await servicio.RegistrarValorReferenciaDTO(new ApiClientLibrary.Models.ValorReferenciaDTO
{
    id = string.Empty,
    idProducto = "68c06e90c55c585f0beafeb2",
    idPrueba = "68c06b94c55c585f0beafe92",
    valor = 5,
    valor2 = 5,
    unidad = "adimensional",
    comparacion = "RANGO",
    fechaRegistro = DateTime.Now
});
Console.WriteLine(response);

var response = await servicio.RegistrarProductoDTO(new ApiClientLibrary.Models.ProductoDTO
{
    id = string.Empty,
    codigoFabricante = "MTO230",
    descripcion = "CABLE 12AWG ROJO",
    descripcionCorta = "TERMINAL P/CABLE DE POT CONECTAR A GIS",
    tipoFabricacion = "LOTE",
    unidad = "m",
    norma = "68c06a3fc55c585f0beafe7e",  
    prototipo = "68c0691ec55c585f0beafe68", 
    estatus = "ACTIVO",
    fechaRegistro = DateTime.Now,
    pruebas = new List<string>  
    {
        "68c06b94c55c585f0beafe92",
        "68c06d58c55c585f0beafea8"
    }
});
Console.WriteLine(response);*/

var response = await servicio.RegistrarPruebaDTO(new ApiClientLibrary.Models.PruebaDTO
{
    id = string.Empty,
    nombre = "Inspeccion visual y dimensional",
    estatus = "ACTIVA",
    tipoPrueba = "ACEPTACION",
    tipoResultado = "VALOR_REFERENCIA",
    fechaRegistro = DateTime.Now
});
Console.WriteLine(response);