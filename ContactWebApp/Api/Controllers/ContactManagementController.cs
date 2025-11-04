using Microsoft.AspNetCore.Mvc;


public class ContactManagement : BaseController
{
    private ContactStorage _contactStorage;

    public ContactManagement(ContactStorage contactStorage)
    {
        _contactStorage = contactStorage;
    }

    [HttpPost("contacts")]
    public IActionResult Create([FromBody]Contact contact)
    {
        if (!_contactStorage.AddContact(contact))
            return Conflict("Контакт с таким ID уже существует");
        
        return Created($"/contacts/{contact.Id}", contact);
    }

    [HttpGet("contacts")]
    public ActionResult<List<Contact>> GetContacts()
    {
        return Ok(_contactStorage.GetContacts());
    }

    [HttpGet("contacts/{id}")]
    public ActionResult<Contact> GetContact(int id)
    {        
        if (id <= 0)
            return BadRequest("Некорректный id");

        var contact = _contactStorage.GetContactById(id);
        if (contact is null)
            return NotFound($"Контакт с ID {id} не найден.");

        return Ok(contact);
    }


    [HttpDelete("contacts/{id}")]
    public IActionResult DeleteById(int id)
    {
        if(!_contactStorage.DeleteContact(id))
            return BadRequest("Ошибка id");
        return NoContent();
    }

    [HttpPut("contacts/{id}")]
    public IActionResult UpdateById([FromBody] ContactDto contactDto, int id)
    {
        if(!_contactStorage.UpdateContact(contactDto, id))
            return Conflict("A contact with the same ID is not exists.");
        return Ok();
    }
}