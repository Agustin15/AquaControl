using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model
{
    public class WaterPlantationLogDto
    {
        public int Id { get; set; }

        public DateTime? DatetimeStart { get; set; }

        public DateTime? DatetimeEnd { get; set; }


        [Required(ErrorMessage = "Tipo de riego no puede estar vacio")]
        [AllowedValues(["Automatico", "Manual"], ErrorMessage = "Tipo de riego debe ser manual o automatico")]
        public string Type { get; set; } = null!;


        [Required(ErrorMessage = "Estado del riego no pude estar vacio")]
        [AllowedValues(["En curso", "Completado", "Fallido", "Interrumpido"],
            ErrorMessage = "Estado de riego solo acepta los valores:Completado - En curso - Fallido - Interrumpido")]
        public string State { get; set; } = null!;

        [Required(ErrorMessage = "Nivel del tanque de agua previo al riego no puede estar vacio")]
        [Range(0, 100, ErrorMessage = "Nivel del tanque debe estar entre 0 y 100")]
        public decimal LevelTankBefore { get; set; }

        [Range(0, 100, ErrorMessage = "Nivel del tanque debe estar entre 0 y 100")]
        public decimal? LevelTankAfter { get; set; }

        [Required(ErrorMessage = "Nivel de humedad de la plantacion previo al riego no puede estar vacio")]
        [Range(0, 100, ErrorMessage = "Nivel de humedad debe estar entre 0 y 100")]
        public int HumidityBefore { get; set; }

        [Range(0, 100, ErrorMessage = "Nivel de humedad debe estar entre 0 y 100")]
        public int? HumidityAfter { get; set; }

        [Required(ErrorMessage = "Registro de riego debe estar asociado a una plantacion")]
        public int IdPlantation { get; set; }

        [Required(ErrorMessage = "Registro de riego debe estar asociado a un tanque")]
        public int IdTank { get; set; }


        public WaterPlantationLogDto()
        {
        }

        public WaterPlantationLogDto(int id, string type, string state, decimal levelTankBefore, decimal levelTankAfter,
            int humidityBefore, int humidityAfter, int idTank, int idPlantation, DateTime? datetimeStart, DateTime? datetimeEnd)
        {

            Id = id;
            State = state.Trim();
            Type = type.Trim();
            LevelTankBefore = levelTankBefore;
            LevelTankAfter = levelTankAfter;
            HumidityBefore = humidityBefore;
            HumidityAfter = humidityAfter;
            IdTank = idTank;
            IdPlantation = idPlantation;
            DatetimeStart = datetimeStart;
            DatetimeEnd = datetimeEnd;
        }
    }

}
