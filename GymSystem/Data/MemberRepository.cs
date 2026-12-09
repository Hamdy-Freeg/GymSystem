using GymSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GymSystem.Data
{
    public static class MemberRepository
    {
        private static readonly string FilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "members.json");

        private static List<Member> LoadAll()
        {
            if (!File.Exists(FilePath))
                return new List<Member>();

            string json = File.ReadAllText(FilePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<Member>();

            return JsonSerializer.Deserialize<List<Member>>(json) ?? new List<Member>();
        }

        private static void SaveAll(List<Member> members)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(members, options);
            File.WriteAllText(FilePath, json);
        }

        public static bool EmailExists(string email)
        {
            List<Member> members = LoadAll();
            return members.Any(m => m.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public static void AddMember(Member member)
        {
            List<Member> members = LoadAll();
            members.Add(member);
            SaveAll(members);
        }

        public static Member? Authenticate(string email, string password)
        {
            List<Member> members = LoadAll();
            return members.FirstOrDefault(m =>
                m.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                m.Password == password);
        }
    }
}
