////using Apartments.Core.Services;
////using Apartments.Models;
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.Extensions.Configuration;
////using Microsoft.IdentityModel.Tokens;
////using System.IdentityModel.Tokens.Jwt;
////using System.Security.Claims;
////using System.Text;

////// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

////namespace Apartments.Controllers
////{
////    [Route("api/[controller]")]
////    [ApiController]
////    public class AuthController : ControllerBase
////    {

////        private readonly IUsersService _usersService;
////        private readonly IConfiguration _configuration;


////        public AuthController(IUsersService usersService, IConfiguration configuration)
////        {
////            _usersService = usersService;
////            _configuration = configuration;
////        }
////        [HttpPost]
////        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
////        {
////            var user = await _usersService.GetByName(loginModel.UserName, loginModel.Password);
////            if (user != null)
////            {
////                var claims = new List<Claim>()
////                {
////                    new Claim(ClaimTypes.Name, user.UserName),
////                    new Claim(ClaimTypes.Role, user.Role== 0 ? "manager" : "patient")
////                };
////                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
////                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
////                var tokeOptions = new JwtSecurityToken(
////                    issuer: _configuration["JWT:Issuer"],
////                    audience: _configuration["JWT:Audience"],
////                    claims: claims,
////                    expires: DateTime.Now.AddMinutes(6),
////                    signingCredentials: signinCredentials
////                );
////                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
////                return Ok(new { Token = tokenString , User = user });
////            }
////            return Unauthorized();
////        }
////    }
////}

//// Apartments/Controllers/AuthController.cs

//// using directives קיימים:
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks; // נשאר
//using Microsoft.EntityFrameworkCore; // נשאר

//// using directives שהיו חסרים או שגויים לפי מבנה התיקיות שלך:
//using Apartments.Core.Services;   // עבור IUsersService, IPatientService
//using Apartments.Core.DTOs;       // עבור RegisterRequest
//using Apartments.Core.Entitise;   // עבור Users, patient, ו-eRole
//using Apartments.Data;            // עבור ApplicationDbContext
//using System.Collections.Generic; // עבור List<Claim>
//using Apartments.Models;

//namespace Apartments.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthController : ControllerBase
//    {
//        private readonly IUsersService _usersService;
//        private readonly IPatientService _patientService;
//        private readonly IConfiguration _configuration;
//        private readonly DataContext _context; // **תיקון: השם הוא DataContext.cs לפי התמונה**

//        public AuthController(IUsersService usersService, IPatientService patientService, IConfiguration configuration, DataContext context) // **תיקון: DataContext**
//        {
//            _usersService = usersService;
//            _patientService = patientService;
//            _configuration = configuration;
//            _context = context;
//        }

//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
//        {
//            var user = await _usersService.GetByName(loginModel.UserName, loginModel.Password);
//            if (user != null)
//            {
//                var claims = new List<Claim>()
//                {
//                    new Claim(ClaimTypes.Name, user.UserName),
//                    // **תיקון: המרה לסטרינג של Role.Name (אם יש eRole.Name) או המרה מפורשת**
//                    new Claim(ClaimTypes.Role, user.Role == Apartments.Core.Entitise.eRole.manager ? "manager" : "patient")
//                };
//                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
//                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
//                var tokeOptions = new JwtSecurityToken(
//                    issuer: _configuration["JWT:Issuer"],
//                    audience: _configuration["JWT:Audience"],
//                    claims: claims,
//                    expires: DateTime.Now.AddMinutes(6),
//                    signingCredentials: signinCredentials
//                );
//                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
//                return Ok(new { Token = tokenString, User = user });
//            }
//            return Unauthorized();
//        }

//        [HttpPost("register")]
//        public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest) // **תיקון: RegisterRequest זמין כעת**
//        {
//            // 1. אימות קלט ראשוני
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            // 2. בדיקה אם שם המשתמש כבר קיים במסד הנתונים
//            // **תיקון: ApplicationDbContext שונה ל-DataContext**
//            if (await _context.Users.AnyAsync(u => u.UserName == registerRequest.UserName))
//            {
//                return BadRequest(new { message = "שם המשתמש כבר קיים." });
//            }

//            // 3. יצירת אובייקט User (משתמש חדש)
//            var user = new Users // **תיקון: שינוי מ-User ל-Users**
//            {
//                UserName = registerRequest.UserName,
//                // **תיקון שגיאה CS0117: 'Users' does not contain a definition for 'PasswordHash'**
//                // השדה בטבלה שלך נקרא 'Password', לכן במודל הוא 'Password'.
//                // **חשוב ביותר:** כאן את חייבת לגבב את הסיסמה (Hash Password)!
//                // לעולם אל תשמרי סיסמאות בטקסט רגיל במסד הנתונים.
//                // הדוגמה הנוכחית היא רק למטרת הדגמה והיא לא מאובטחת.
//                // אם התקנת את BCrypt.Net.Next, תוכלי להשתמש בזה:
//                // Password = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password),
//                Password = registerRequest.Password, // **תיקון: registerRequest.Password (P גדולה) ולא registerRequest.password**
//                // **תיקון שגיאה CS0266: Cannot implicitly convert type 'int' to 'Apartments.Core.Entitise.Users.eRole'**
//                // נניח ש-1 מייצג את תפקיד "לקוח" (patient) כברירת מחדל
//                Role = Apartments.Core.Entitise.eRole.patient // **תיקון: המרה מפורשת ל-enum**
//            };

//            // 4. שמירת המשתמש החדש באמצעות ה-IUsersService
//            var createdUser = await _usersService.AddUserAsync(user); // **תיקון: AddUserAsync (לא RegisterUser)**

//            // 5. יצירת אובייקט Patient (לקוח חדש)
//            var newPatient = new patient // **תיקון: ודאי שזהו השם הנכון של קלאס ה-entity patient (p קטנה)**
//            {
//                Name = registerRequest.Name,
//                // **תיקון: שימוש בשמות המאפיינים הנכונים ב-RegisterRequest DTO**
//                PhoneNumber = registerRequest.PhoneNumber,
//                Email = registerRequest.Email,
//                Adress = registerRequest.Adress, // שימי לב: Adress עם S אחת לפי ה-DTO שלך
//                Preferred_area = registerRequest.PreferredArea,
//                UserId = createdUser.Id, // קישור הלקוח למזהה הייחודי של המשתמש שנוצר זה עתה
//                BrokerId = registerRequest.BrokerId // **תיקון: הקצאת BrokerId מה-DTO. זה יעבוד אם הוא int? ב-patient entity**
//            };

//            // 6. שמירת הלקוח החדש באמצעות ה-IPatientService
//            await _patientService.Add(newPatient); // **תיקון: Add (ולא AddPatient), לפי ה-IPatientService שהיה לך**

//            // 7. החזרת תגובת הצלחה
//            return Ok(new { message = "נרשמת בהצלחה!" });
//        }

//        // פונקציה פרטית לגיבוב סיסמאות (יש לממש בצורה מאובטחת!)
//        private string HashPassword(string password)
//        {
//            // אם את משתמשת ב-BCrypt.Net.Next, תוכלי להשתמש כך:
//            // return BCrypt.Net.BCrypt.HashPassword(password);
//            // אם לא, זהו רק placeholder. חשוב ליישם גיבוב אמיתי!
//            return password; // **לא מאובטח!**
//        }
//    }
//}

// Apartments/Controllers/AuthController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // נשאר
using Apartments.Core.Services;
using Apartments.Core.DTOs;
using Apartments.Core.Entitise;
using Apartments.Data;
using System.Collections.Generic;
using Apartments.Models;
// using Apartments.Models; // **הערה: אם LoginModel מוגדר כאן, צריך להשאיר את זה**
// אצלך LoginModel לא הוגדר כאן בקוד שהועלה, אלא רק ב-AuthService באנגולר.
// אם ה-LoginModel של הקונטרולר נמצא בפרויקט אחר, ודאי שה-using שלו קיים.
// אם ה-LoginModel הוא מודל פנימי לקונטרולר, הוא צריך להיות מוגדר איפשהו.
// נניח ש-LoginModel נמצא ב-Apartments.Core.DTOs או במקום דומה.

namespace Apartments.Controllers
{
    [Route("api/[controller]")] // זה אומר שהנתיב יהיה /api/Auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly IPatientService _patientService;
        private readonly IConfiguration _configuration;
        private readonly DataContext _context;

        public AuthController(IUsersService usersService, IPatientService patientService, IConfiguration configuration, DataContext context)
        {
            _usersService = usersService;
            _patientService = patientService;
            _configuration = configuration;
            _context = context;
        }

        [HttpPost("login")] // הנתיב המלא יהיה /api/Auth/login
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            // ודאי ש-LoginModel הוא אותו אובייקט כמו באנגולר.
            // אם הוא מוגדר בפרויקט אחר, ודאי שיש using מתאים.
            var user = await _usersService.GetByName(loginModel.UserName, loginModel.Password);
            if (user != null)
            {
                var claims = new List<Claim>()
{
    new Claim(ClaimTypes.Name, user.UserName),
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),   // <-- הוספה חשובה!
    new Claim(ClaimTypes.Role, user.Role.ToString().ToLower()),
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())

};

                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
                var tokeOptions = new JwtSecurityToken(
                    issuer: _configuration["JWT:Issuer"],
                    audience: _configuration["JWT:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(6),
                    signingCredentials: signinCredentials
                );
                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
                return Ok(new { Token = tokenString, User = user });
            }
            return Unauthorized();
        }

        [HttpPost("register")] // הנתיב המלא יהיה /api/Auth/register
        public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
        {
            // 1. אימות קלט ראשוני
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. בדיקה אם שם המשתמש כבר קיים במסד הנתונים
            if (await _context.UsersDB.AnyAsync(u => u.UserName == registerRequest.UserName)) // **תיקון: UsersDB במקום Users**
            {
                return BadRequest(new { message = "שם המשתמש כבר קיים." });
            }

            // 3. יצירת אובייקט Users (משתמש חדש)
            var newUser = new Users
            {
                UserName = registerRequest.UserName,
                // **חשוב ביותר: גבוב סיסמאות!**
                // אם BCrypt.Net.Next מותקן:
                // Password = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password),
                Password = registerRequest.Password, // **לא מאובטח!**
                Role = eRole.patient // תפקיד המשתמש החדש הוא "לקוח"
            };

            // 4. שמירת המשתמש החדש באמצעות ה-IUsersService
            // **הנחה**: _usersService.Add אמור להחזיר את האובייקט user עם ה-ID המעודכן שלו
            var createdUser = await _usersService.AddUserAsync(newUser); // **תיקון: Add (ולא AddUserAsync)**
            // אם ה-Add method לא מחזיר את האובייקט, תצטרכי לשלוף אותו שוב או לוודא ש-Id שלו מתעדכן.
            // הפתרון הכי טוב: לוודא ש-Add method ב-Service קורא ל-context.SaveChangesAsync()
            // ואז ה-Id של newUser (שהוא אותו האובייקט שנשלח ל-Add) יהיה זמין אחרי קריאת ה-await.
            // לכן, נשתמש ב-newUser.Id בהנחה שה-Service מעדכן אותו.

            // 5. יצירת אובייקט patient (לקוח חדש)
            var newPatient = new patient
            {
                Name = registerRequest.Name,
                PhoneNumber = registerRequest.PhoneNumber,
                Email = registerRequest.Email,
                Address = registerRequest.Adress, // **נשאר 'Adress' להתאמה ל-Entity**
                Preferred_area = registerRequest.PreferredArea,
                UserId = createdUser.Id, // קישור הלקוח למזהה הייחודי של המשתמש שנוצר זה עתה
                BrokerId = registerRequest.BrokerId // Nullable int
            };

            // 6. שמירת הלקוח החדש באמצעות ה-IPatientService
            await _patientService.Add(newPatient); // **תיקון: Add (ולא AddPatient)**

            // 7. החזרת תגובת הצלחה
            return Ok(new { message = "נרשמת בהצלחה!" });
        }

        // פונקציה פרטית לגיבוב סיסמאות (יש לממש בצורה מאובטחת!)
        private string HashPassword(string password)
        {
            // אם את משתמשת ב-BCrypt.Net.Next, תוכלי להשתמש כך:
            // return BCrypt.Net.BCrypt.HashPassword(password);
            return password; // **לא מאובטח!**
        }
    }
}