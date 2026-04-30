<?php
namespace Ways\Manager\Implementations{

    use Ways\Manager\Contracts\IProductManager;
    use Ways\Model\DTO\BrandDTO;
    use Ways\Repository\Implementations\BrandRepository;
    use Ways\Repository\Implementations\GroupRepository;

    class ProductManager implements IProductManager
    {
        private $_brandRepository;
        private $_groupRepository;

        public function __construct()
        {
            $this->_brandRepository = new BrandRepository(); 
            $this->_groupRepository = new GroupRepository(); 
        }
        
        public function GetBrand(int $id) : BrandDTO
        {
            return $this->_brandRepository->Get($id);

        }
        public function GetBrands(){
            $this->_brandRepository->GetAll();
        }
        public function CreateBrand(object $data){}
        public function SetBrand(object $data){}
        public function DeleteBrand(object $data, bool $hardDelete = false){}

        public function GetGroup(int $id){}
        public function GetGroups(){}
        public function CreateGroup(object $data){}
        public function SetGroup(object $data){}
        public function DeleteGroup(object $data, bool $hardDelete = false){}
    }
}