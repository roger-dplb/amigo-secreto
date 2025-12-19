namespace amigosecreto.Exceptions;

public class NotFoundException(string name, object key) : Exception($"{name} ({key}) não foi encontrado.");