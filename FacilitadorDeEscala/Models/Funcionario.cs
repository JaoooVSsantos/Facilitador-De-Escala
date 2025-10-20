using System;
using System.Collections.Generic;
using System.Linq;

namespace FacilitadorDeEscala.Models
{
    public class Funcionario
    {
        public string Nome { get; set; } = string.Empty;
        public int NumeroFolgas { get; set; } = 2;
        public List<int> FolgasPreferenciais { get; set; } = new();
        public int? UltimaFolgaAnterior { get; set; } = null;

        // Preenchido após gerar a escala
        public bool[] FolgasNaEscala { get; set; } = Array.Empty<bool>();
    }
}
