<?php
namespace Ways\Repository\Contracts {

    interface IRepository
    {
        public function Get(int $id) : object;
        public function GetAll() : array;
        public function GetFiltered(string $filter) : array;

        public function Create(object $data) : bool;
        public function Update(object $data) : bool;

        public function Delete(int $id) : bool;
        public function Destroy(int $id) : bool;
    }
}