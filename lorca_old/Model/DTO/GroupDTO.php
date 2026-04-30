<?php
namespace Ways\Model\DTO 
{

    use DateTime;

    class GroupDTO
    {
        public int $id;
        public string $nombre;
        public float $margen;
        public bool $ofertaCantidad;
        public bool $ofertaDirecta;		
        public string $descripcion;
        public float $cantidad;
        public float $precio;
        public float $descuento;
        public bool $dias;
        public DateTime $dDesde;       
        public DateTime $dHasta;       
        public bool $horas;       
        public DateTime $hDesde;       
        public DateTime $hHasta;  
    }
}