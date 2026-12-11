from abc import ABC, abstractmethod
from decimal import Decimal

class ThanhToan(ABC):
    @abstractmethod
    def ThanhToan(self,sotien:Decimal):
        pass