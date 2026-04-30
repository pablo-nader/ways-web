<?php
namespace Ways\Repository\Implementations {

    use Exception;
    use Ways\Repository\Contracts\IRepository;

    class Repository extends PDOConnection implements IRepository
    {
        protected $table = null;
        private $query;
        
        public function __construct()
        {
            $this->Connect();
        }

        public function Get(int $id) : object
        {   
            $this->TableDefined();
            $this->query = "SELECT * FROM $this->table WHERE id = '$id'";
            return new class {};

        }

        public function GetAll() : array
        {
            $this->TableDefined();
            $this->query = "SELECT * FROM $this->table";
            return [];
        }

        public function GetFiltered(string $filter) : array
        {
            $this->TableDefined();
            $this->query = "SELECT * FROM $this->table WHERE $filter";
            return[];
        }

        public function Create(object $data) : bool
        {
            $this->TableDefined();
            return false;

        }
        public function Update(object $data) : bool
        {
            $this->TableDefined();
            return false;
        }

        public function Delete(int $id) : bool
        {
            $this->TableDefined();
            $this->query = "UPDATE $this->table SET deleted_at = CURDATE() WHERE id = '$id'";
            return false;
        }
        public function Destroy(int $id) : bool
        {
            $this->TableDefined();
            $this->query = "DELETE FROM $this->table WHERE id = '$id'";
            return false;
        }

        private function TableDefined()
        {
            if (!$this->table || $this->table == null) {
                throw new Exception("No se definió el nombre de la tabla.");
            }
        }

    }
}