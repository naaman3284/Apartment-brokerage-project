using Apartments.Core.DTOs;
using Apartments.Core.Entitise;
using Apartments.Core.Services;
using Apartments.Data;
using Apartments.Core.Entitise;
using Apartments.Models;
using Apartmrnts.Service;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Apartments.Core.Entitise.Users;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Apartments.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "manager")]
    public class brokers : ControllerBase
    {
        private readonly IBrokerService _brokerService;
        private readonly IMapper _Mapper;
        private readonly IUsersService _usersService;
        private readonly IPatientService _petientService;
        private readonly IEmailService _emailService;
        private readonly IPatientService _patientService;





        public brokers(IBrokerService brokerService, IMapper map, IUsersService usersService, IEmailService emailService, IPatientService patientService)
        {
            _brokerService = brokerService;
            _Mapper = map;
            _usersService = usersService;
            _emailService = emailService;
            _patientService = patientService;
        }

        // GET: api/<brokers>
        [HttpGet]
        [AllowAnonymous]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult> Get()
        {
            var brokerList = await _brokerService.GetAll();
            var brokers = _Mapper.Map<IEnumerable<BrokerDto>>(brokerList);
            return Ok(brokers);
        }
        [HttpGet("{id}")]
        [AllowAnonymous]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult<BrokerDto>> GetById(int id)
        {
            var bro = await _brokerService.GetById(id);
            if (bro == null)
            {
                return NotFound();
            }

            var brokerDto = _Mapper.Map<BrokerDto>(bro);
            return Ok(brokerDto);
        }

        // POST api/<brokers>
        [HttpPost]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult> Post([FromBody] BrokerPostModel b)
        {
            var user = new Users { UserName = b.UserName, Password = b.Password, Role = eRole.manager };
            var User = await _usersService.AddUserAsync(user);
            var newbroker = _Mapper.Map<Broker>(b);
            newbroker.user = User;
            newbroker.UserId = User.Id;
            var broker = await _brokerService.GetById(newbroker.Id);
            if (broker != null)
            {
                return Conflict();
            }
            await _brokerService.Add(newbroker);
            return Ok();

        }


        //[HttpPut("{id}")]
        //public async Task<ActionResult> Put(int id, [FromBody] BrokerUpdateDto b)
        //{
        //    var brokerToUpdate = _Mapper.Map<Broker>(b);
        //    var result = await _brokerService.Put(id, brokerToUpdate);

        //    if (result != null)
        //    {
        //        return Ok();
        //    }

        //    return NotFound();
        //}
        [HttpPut("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult> Put(int id, [FromBody] BrokerUpdateDto b)
        {
            // 1. קבלת המתווך הקיים
            var existingBroker = await _brokerService.GetById(id);
            if (existingBroker == null)
                return NotFound();

            // 2. עדכון שדות ידני - ללא מיפוי אוטומטי כדי לא למחוק שדות רגישים
            existingBroker.Name = b.Name;
            existingBroker.Phone_number = b.Phone_number;
            existingBroker.Email = b.Email;
            existingBroker.Adress = b.Adress;

            // 3. שמירת השינויים
            var result = await _brokerService.Put(id, existingBroker);

            if (result != null)
                return Ok();

            return StatusCode(500, "Failed to update broker");
        }


        // DELETE api/<brokers>/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "manager")]
        public async Task<ActionResult> Delete(int id)
        {
            var bro = await _brokerService.Remove(id);
            if (bro != null)
            {
                return Ok();
            }
            return NotFound();
        }

        [Authorize]
        [HttpPost("assign-client")]
        public async Task<IActionResult> AssignClientToBroker([FromBody] AssignClientDto dto)
        {
            await _patientService.AssignToBroker(dto.ClientId, dto.BrokerId);

            var broker = await _brokerService.GetById(dto.BrokerId);
            if (broker == null || string.IsNullOrEmpty(broker.Email))
                return BadRequest("לא ניתן לשלוח מייל - כתובת המייל של המתווך חסרה.");

            var subject = "לקוח חדש הוקצה לך";
            var body = $"שלום {broker.Name},\n\nלקוח חדש (ID: {dto.ClientId}) שויך אליך דרך המערכת.\n\nבהצלחה!";

            try
            {
                await _emailService.SendEmailAsync(broker.Email, subject, body);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה בשליחת מייל: {ex.Message}");
            }

            return Ok();
        }



    }
}
