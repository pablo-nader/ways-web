<?php
namespace Ways\Repository\Implementations {

    use Ways\Repository\Contracts\IBrandRepository;

    class BrandRepository extends Repository implements IBrandRepository
    {
        protected $table = 'articulos';

    }
}