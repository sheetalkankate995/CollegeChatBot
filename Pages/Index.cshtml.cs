using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CollegeChatBot.Pages
{
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }

        public JsonResult OnGetResponse(string message)
        {
            string response = GetChatbotResponse(message);

            return new JsonResult(new
            {
                response = response
            });
        }

        private string GetChatbotResponse(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return "Please enter a question.";
            }

            string q = message.ToLower().Trim();


            // GREETING

            if (q == "hi" ||
                q == "hello" ||
                q == "hey" ||
                q == "hii" ||
                q == "good morning" ||
                q == "good afternoon")
            {
                return "Hello! 👋 Welcome to AKSHARA DEGREE COLLEGE FOR WOMEN. How can I help you?";
            }


            // ABOUT COLLEGE

            if (q.Contains("about college") ||
                q.Contains("about akshara") ||
                q.Contains("tell me about college") ||
                q.Contains("college information"))
            {
                return "AKSHARA DEGREE COLLEGE FOR WOMEN provides quality education that empowers students with knowledge, skills and confidence. The college focuses on strong academic foundations, practical exposure, skill development, confidence, creativity and leadership.";
            }


            // VISION

            if (q.Contains("vision") ||
                q.Contains("college vision"))
            {
                return "The college focuses on long-term educational success through visionary leadership, continuous growth and high standards.";
            }


            // COLLEGE TIMINGS

            if (q == "timing" ||
                q == "timings" ||
                q == "time" ||
                q == "college timing" ||
                q == "college timings" ||
                q == "college time" ||
                q == "college hours" ||
                q == "working hours" ||
                q.Contains("what are the timings") ||
                q.Contains("what is the timing") ||
                q.Contains("when does college open"))
            {
                return "🕘 College Timings:\n\nThe college timings are from 9:30 AM to 3:20 PM.";
            }


            // LOCATION

            if (q.Contains("location") ||
                q.Contains("address") ||
                q.Contains("campus location") ||
                q.Contains("where is the college") ||
                q.Contains("where is college"))
            {
                return "📍 Campus Location:\n\n" +
                       "3-5-107/16, Pillar No. 143,\n" +
                       "Attapur Village,\n" +
                       "Rajendra Nagar Mandal,\n" +
                       "Hyderabad - 048.";
            }


            // CONTACT NUMBER

            if (q.Contains("contact number") ||
                q.Contains("phone number") ||
                q.Contains("college phone") ||
                q.Contains("college contact") ||
                q.Contains("mobile number"))
            {
                return "📞 College Contact Numbers:\n\n" +
                       "040-35688256\n" +
                       "+91 90638 87903";
            }


            // EMAIL

            if (q.Contains("email") ||
                q.Contains("email address") ||
                q.Contains("email id") ||
                q.Contains("mail"))
            {
                return "📧 College Email:\n\naksharadcw@gmail.com";
            }


            // ALL COURSES

            if (q.Contains("courses available") ||
                q.Contains("courses offered") ||
                q.Contains("what courses") ||
                q.Contains("courses do you offer") ||
                q.Contains("list of courses") ||
                q.Contains("all courses"))
            {
                return "🎓 COURSES OFFERED:\n\n" +

                       "INTERMEDIATE:\n" +
                       "• MPC\n" +
                       "• BiPC\n" +
                       "• ACE\n" +
                       "• MEC\n" +
                       "• MBPC\n\n" +

                       "UNDERGRADUATE:\n" +
                       "• BCA\n" +
                       "• B.Com (Honours)\n" +
                       "• B.Com (Computers)\n" +
                       "• BBA\n" +
                       "• B.Sc (Nutrition)\n" +
                       "• B.Sc (Biotechnology)\n" +
                       "• B.Sc (Microbiology)\n" +
                       "• BZC\n\n" +

                       "POSTGRADUATE:\n" +
                       "• MCA\n" +
                       "• MBA\n" +
                       "• M.Sc (Clinical Nutrition)\n" +
                       "• M.Sc (Applied Nutrition)\n" +
                       "• M.Sc (Nutrition & Dietetics)";
            }


            // INTERMEDIATE

            if (q.Contains("intermediate") ||
                q.Contains("inter courses"))
            {
                return "📚 INTERMEDIATE COURSES:\n\n" +
                       "• MPC\n" +
                       "• BiPC\n" +
                       "• ACE\n" +
                       "• MEC\n" +
                       "• MBPC";
            }


            // DEGREE

            if (q.Contains("degree courses") ||
                q.Contains("degree course") ||
                q.Contains("undergraduate") ||
                q.Contains("ug courses"))
            {
                return "🎓 UNDERGRADUATE COURSES:\n\n" +
                       "• BCA\n" +
                       "• B.Com (Honours)\n" +
                       "• B.Com (Computers)\n" +
                       "• BBA\n" +
                       "• B.Sc (Nutrition)\n" +
                       "• B.Sc (Biotechnology)\n" +
                       "• B.Sc (Microbiology)\n" +
                       "• BZC";
            }


            // PG

            if (q.Contains("pg courses") ||
                q.Contains("postgraduate") ||
                q.Contains("post graduation"))
            {
                return "🎓 POSTGRADUATE COURSES:\n\n" +
                       "• MCA\n" +
                       "• MBA\n" +
                       "• M.Sc (Clinical Nutrition)\n" +
                       "• M.Sc (Applied Nutrition)\n" +
                       "• M.Sc (Nutrition & Dietetics)";
            }


            // BCA

            if (q.Contains("bca"))
            {
                return "🎓 BCA (Bachelor of Computer Applications) is an Undergraduate course offered at AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // BBA

            if (q.Contains("bba"))
            {
                return "🎓 BBA (Bachelor of Business Administration) is an Undergraduate course offered at AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // B.COM

            if (q.Contains("bcom") ||
                q.Contains("b.com") ||
                q.Contains("commerce"))
            {
                return "🎓 B.Com courses available:\n\n" +
                       "• B.Com (Honours)\n" +
                       "• B.Com (Computers)";
            }


            // MCA

            if (q.Contains("mca"))
            {
                return "🎓 MCA (Master of Computer Applications) is a Postgraduate course offered at AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // MBA

            if (q.Contains("mba"))
            {
                return "🎓 MBA (Master of Business Administration) is a Postgraduate course offered at AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // NUTRITION

            if (q.Contains("nutrition"))
            {
                return "🥗 Nutrition-related courses:\n\n" +
                       "• B.Sc (Nutrition)\n" +
                       "• M.Sc (Clinical Nutrition)\n" +
                       "• M.Sc (Applied Nutrition)\n" +
                       "• M.Sc (Nutrition & Dietetics)";
            }


            // BIOTECHNOLOGY

            if (q.Contains("biotechnology") ||
                q.Contains("biotech"))
            {
                return "🧬 B.Sc (Biotechnology) is an Undergraduate course offered by AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // MICROBIOLOGY

            if (q.Contains("microbiology"))
            {
                return "🔬 B.Sc (Microbiology) is an Undergraduate course offered by AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // ADMISSIONS

            if (q.Contains("admission") ||
                q.Contains("admissions") ||
                q.Contains("apply for admission") ||
                q.Contains("how to apply") ||
                q.Contains("join college"))
            {
                return "📝 ADMISSIONS:\n\n" +
                       "• Eligibility criteria\n" +
                       "• Documents required\n" +
                       "• Enquiry form\n\n" +
                       "For current admission details, please contact the college admission office.";
            }


            // ELIGIBILITY

            if (q.Contains("eligibility") ||
                q.Contains("eligible"))
            {
                return "📝 Eligibility criteria may vary depending on the course. Please contact the college admission office for the latest eligibility requirements.";
            }


            // DOCUMENTS

            if (q.Contains("documents") ||
                q.Contains("documents required") ||
                q.Contains("document required"))
            {
                return "📄 Required documents may vary depending on the course. Please contact the college admission office for the current list of required documents.";
            }


            // ENQUIRY

            if (q.Contains("enquiry") ||
                q.Contains("inquiry"))
            {
                return "For admission enquiries, please contact:\n\n" +
                       "📞 040-35688256\n" +
                       "📞 +91 90638 87903\n" +
                       "📧 aksharadcw@gmail.com";
            }


            // FEES

            if (q.Contains("fees") ||
                q.Contains("fee") ||
                q.Contains("course fee") ||
                q.Contains("college fee"))
            {
                return "💰 For current course fee details, please contact:\n\n" +
                       "📞 040-35688256\n" +
                       "📞 +91 90638 87903";
            }


            // LIBRARY

            if (q.Contains("library"))
            {
                return "📚 Yes, the college library is AVAILABLE.";
            }


            // FACILITIES

            if (q.Contains("facilities") ||
                q.Contains("facility"))
            {
                return "🏫 The college focuses on quality education, practical learning, skill development and a supportive learning environment. A library is also available.";
            }


            // CAREER

            if (q.Contains("career") ||
                q.Contains("career guidance"))
            {
                return "The college aims to develop students' academic knowledge, practical skills, confidence, creativity and leadership to prepare them for successful careers.";
            }


            // WORKING DAYS

            if (q.Contains("working days") ||
                q.Contains("working day"))
            {
                return "For information about working days and holidays, please contact the college administration.";
            }


            // PRINCIPAL / MANAGEMENT

            if (q.Contains("principal") ||
                q.Contains("management"))
            {
                return "For information about the college management and principal, please contact the college administration.";
            }


            // THANK YOU

            if (q == "thank you" ||
                q == "thanks" ||
                q == "thankyou")
            {
                return "You're welcome! 😊 Feel free to ask me anything about AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // GOODBYE

            if (q == "bye" ||
                q == "goodbye")
            {
                return "Goodbye! 👋 Thank you for contacting AKSHARA DEGREE COLLEGE FOR WOMEN.";
            }


            // DEFAULT RESPONSE

            return "Sorry, I couldn't understand your question. 😕\n\n" +
                   "You can ask me about:\n\n" +
                   "• College information\n" +
                   "• Courses\n" +
                   "• Intermediate\n" +
                   "• Degree\n" +
                   "• PG\n" +
                   "• BCA / BBA / B.Com\n" +
                   "• MCA / MBA\n" +
                   "• Admissions\n" +
                   "• Eligibility\n" +
                   "• Documents\n" +
                   "• Fees\n" +
                   "• College timings\n" +
                   "• Library\n" +
                   "• Location\n" +
                   "• Contact";
        }
    }
}