
namespace ClienteApi.Model;

public class Cliente
{
    private int _idCliente;
    private string _nome = "";
    private string _cpf = "";
    private string _email = "";
    private string? _telefone;
    private DateTime? _dataNascimento;
    private bool _ativo;

    public Cliente(
        string nome,
        string cpf,
        string email,
        string? telefone,
        DateTime? dataNascimento,
        bool ativo)
    {
        this.Nome = nome;
        this.Cpf = cpf;
        this.Email = email;
        this.Telefone = telefone;
        this.DataNascimento = dataNascimento;
        this.Ativo = ativo;
    }

    public Cliente(
        int idCliente,
        string nome,
        string cpf,
        string email,
        string? telefone,
        DateTime? dataNascimento,
        bool ativo)
    {
        this.IdCliente = idCliente;
        this.Nome = nome;
        this.Cpf = cpf;
        this.Email = email;
        this.Telefone = telefone;
        this.DataNascimento = dataNascimento;
        this.Ativo = ativo;
    }

    public int IdCliente
    {
        get
        {
            return _idCliente;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("O identificador não pode ser negativo.");
            }

            _idCliente = value;
        }
    }

    public string Nome
    {
        get
        {
            return _nome;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
            {
                throw new ArgumentException("O nome deve conter pelo menos dois caracteres.");
            }

            _nome = value.Trim();
        }
    }

    public string Cpf
    {
        get
        {
            return _cpf;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 11)
            {
                throw new ArgumentException("O CPF deve conter 11 caracteres.");
            }

            _cpf = value;
        }
    }

    public string Email
    {
        get
        {
            return _email;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            {
                throw new ArgumentException("Informe um e-mail válido.");
            }

            _email = value.Trim();
        }
    }

    public string? Telefone
    {
        get
        {
            return _telefone;
        }
        private set
        {
            _telefone = value;
        }
    }

    public DateTime? DataNascimento
    {
        get
        {
            return _dataNascimento;
        }
        private set
        {
            _dataNascimento = value;
        }
    }

    public bool Ativo
    {
        get
        {
            return _ativo;
        }
        private set
        {
            _ativo = value;
        }
    }
}