using Firebase.Database;
using Firebase.Database.Query;
using Mvvm.Models;
using System;
using System.Collections.Generic;
using System.Text;
namespace Mvvm.Services
{
    public class FireBaseServices
    {
        private readonly FirebaseClient _firebaseClient;



        public FireBaseServices()
        {
            _firebaseClient = new FirebaseClient(Helpers.General.FirebaseUrl);
        }

        public async Task<bool> SaveAsync(string cName, User obj)//
        {
            try
            {
                // יצירת רשומה חדשה תחת ענף "Users" וקבלת מזהה ייחודי
                var result = await _firebaseClient
                    .Child(cName)
                    .PostAsync(obj);//פקודת שמירה
                                    // עדכון ה-Id של האובייקט המקומי במפתח שנוצר ב-Firebase (אופציונלי)
                obj.Id = result.Key;
                await _firebaseClient
                           .Child(cName)
                           .Child(obj.Id) // המפתח הייחודי ב-Firebase
                           .PutAsync(obj);

                return true;
            }
            catch (Exception ex)
            {
                // כאן ניתן להוסיף לוג לשגיאות
                System.Diagnostics.Debug.WriteLine($"Error saving to Firebase: {ex.Message}");
                return false;
            }
        }
        public async Task<User> GetUserByPasswordAsync(string cName, string value)//login 
        {
            try
            {
                var allItems = await _firebaseClient.Child(cName).OnceAsync<User>();

                // חיפוש העובד לפי מייל בשורה אחת
                var target = allItems.FirstOrDefault(e => e.Object.Password == value);

                if (target == null) return null; // אם לא נמצא, נחזיר null

                // הזרקת המפתח של Firebase לתוך האובייקט והחזרתו
                target.Object.Id = target.Key;
                return target.Object;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
    }
}
