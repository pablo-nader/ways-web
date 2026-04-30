<?php
namespace Ways\Repository\Implementations {

    use Ways\Repository\Contracts\IProductRepository;

    class ProductRepository extends Repository implements IProductRepository
    {
        protected $table = 'articulos';

    }
}