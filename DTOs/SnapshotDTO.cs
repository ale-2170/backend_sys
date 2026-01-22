namespace backend_sys.DTOs
{
    public class SnapshotDTO
    {
        public int Id { get; set; }

        public DateTime FechaHora { get; set; }

        public decimal Temperatura { get; set; }

        public decimal HumedadPorcentaje { get; set; }

    }
}
