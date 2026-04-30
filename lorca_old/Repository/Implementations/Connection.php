<?php
namespace Ways\Repository\Implementations
{
    use PDO;
    use PDOException;
    use Ways;

    class PDOConnection    
    {
        private $engine = ENGINE;
        private $host = HOST;
        private $database = DATABASE;
        private $user = USER;
        private $password = PASSWORD;
        protected $connection = null;

        public function Connect()
        {
            try {
                $this->connection = new PDO("$this->engine:host=$this->host;dbname:$this->database", $this->user, $this->password);
            } catch(PDOException $ex) {

            }
        }


    }
}
    