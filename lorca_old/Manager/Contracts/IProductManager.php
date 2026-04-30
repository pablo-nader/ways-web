<?php
namespace Ways\Manager\Contracts{

    interface IProductManager
    {
        public function GetBrand(int $id);
        public function GetBrands();
        public function CreateBrand(object $data);
        public function SetBrand(object $data);
        public function DeleteBrand(object $data, bool $hardDelete = false);

        public function GetGroup(int $id);
        public function GetGroups();
        public function CreateGroup(object $data);
        public function SetGroup(object $data);
        public function DeleteGroup(object $data, bool $hardDelete = false);
    }
}