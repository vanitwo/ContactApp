public class ContactStorage
{
    private List<Contact> Contacts { get; set; }

    public ContactStorage()
    {
        Contacts = new List<Contact>();

        for (int i = 1; i <= 5; i++)
        {
            Contacts.Add(new Contact()
            {
                Id = i,
                Name = $"Полное имя {i}",
                Email = $"{Guid.NewGuid().ToString().Substring(0, 5)}_{i}@mail.ru"
            });
        }
    }

    public List<Contact> GetContacts()
    {
        return Contacts;
    }

    public Contact GetContactById(int id)
    {
        return Contacts.FirstOrDefault(x => x.Id == id);
    }

    public bool AddContact(Contact contact)
    {
        if (Contacts.Any(item => item.Id == contact.Id))
            return false;

        Contacts.Add(contact);
        return true;
    }

    public bool DeleteContact(int id)
    {
        var contact = Contacts.FirstOrDefault(x => x.Id == id);
        return contact != null && Contacts.Remove(contact);
    }


    public bool UpdateContact(ContactDto contactDto, int id)
    {
        var contact = Contacts.FirstOrDefault(x => x.Id == id);
        if (contact == null)
            return false;

        if (!string.IsNullOrEmpty(contactDto.Name))
            contact.Name = contactDto.Name;

        if (!string.IsNullOrEmpty(contactDto.Email))
            contact.Email = contactDto.Email;

        return true;
    }
}

