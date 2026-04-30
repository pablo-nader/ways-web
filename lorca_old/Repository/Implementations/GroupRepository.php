<?php
namespace Ways\Repository\Implementations {

    use Ways\Repository\Contracts\IGroupRepository;

    class GroupRepository extends Repository implements IGroupRepository
    {
        protected $table = 'grupos';

    }
}