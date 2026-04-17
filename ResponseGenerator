using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot
{
    class ResponseGenerator
    {
        
        private readonly List<string> cybersecurityKeywords = new List<string>
        {
            "password", "passcode", "passphrase", "PIN", "authentication", "authorization",
            "2FA", "MFA", "biometric", "encryption", "decrypt", "cipher", "hash", "salting",
            "phishing", "spear phishing", "whaling", "vishing", "smishing", "spoofing",
            "malware", "virus", "worm", "trojan", "ransomware", "spyware", "adware", "rootkit",
            "firewall", "antivirus", "VPN", "proxy", "HTTPS", "SSL", "TLS", "secure browsing",
            "safe browsing", "incognito", "private mode", "update", "patch", "vulnerability",
            "exploit", "zero-day", "breach", "data leak", "social engineering", "pretexting",
            "baiting", "shoulder surfing", "dumpster diving", "cyber hygiene", "backup",
            "incident response", "CIA triad", "confidentiality", "integrity", "availability"
        };

        
        private readonly Dictionary<string, string> basicResponses = new Dictionary<string, string>
        {
            { "how are you", "I'm just a bot, but I'm fully operational and ready to help!" },
            { "what's your purpose", "My purpose is to educate you about cybersecurity best practices." },
            { "what can i ask you about", "You can ask me about password safety, phishing, safe browsing, malware, and more!" }
        };

       
        private readonly Dictionary<string, string> cyberResponses = new Dictionary<string, string>
        {
            { "password", "Use strong, unique passwords for every account. Consider a password manager." },
            { "passcode", "A passcode is like a numeric password. Avoid simple ones like 1234." },
            { "passphrase", "A passphrase is a sequence of random words. Longer = stronger." },
            { "pin", "Never share your PIN with anyone and avoid obvious numbers like birthdays." },
            { "authentication", "Authentication verifies your identity. Use multi-factor authentication (MFA) whenever possible." },
            { "2fa", "Two-Factor Authentication (2FA) adds an extra layer of security. Enable it!" },
            { "mfa", "Multi-Factor Authentication uses two or more verification methods. It's highly recommended." },
            { "biometric", "Biometrics (fingerprint, face ID) are convenient but can be spoofed. Combine with a PIN." },
            { "encryption", "Encryption scrambles data so only authorised parties can read it." },
            { "decrypt", "Decryption reverses encryption. Keep your private keys safe." },
            { "cipher", "A cipher is an algorithm for encryption/decryption. AES is a common standard." },
            { "hash", "Hashing converts data into a fixed-size string. Used for password storage." },
            { "phishing", "Phishing emails trick you into revealing personal info. Always verify the sender." },
            { "spear phishing", "Spear phishing targets specific individuals. Be extra cautious with unexpected requests." },
            { "whaling", "Whaling attacks target high-profile executives. Verify unusual financial requests." },
            { "vishing", "Vishing is voice phishing over the phone. Never give sensitive info to unsolicited callers." },
            { "smishing", "Smishing uses SMS text messages to lure you to fake websites." },
            { "spoofing", "Spoofing fakes a legitimate email address or phone number. Check headers carefully." },
            { "malware", "Malware includes viruses, worms, trojans. Keep your antivirus updated." },
            { "virus", "A computer virus attaches to files and spreads. Use real-time scanning." },
            { "worm", "Worms self-replicate across networks. Patch your systems." },
            { "trojan", "A trojan disguises itself as legitimate software. Only download from trusted sources." },
            { "ransomware", "Ransomware encrypts your files and demands payment. Regular backups are your best defense." },
            { "spyware", "Spyware monitors your activity. Use anti-spyware tools." },
            { "adware", "Adware displays unwanted ads. It often comes with free software." },
            { "rootkit", "A rootkit hides deep in the system. Use specialised removal tools." },
            { "firewall", "A firewall monitors network traffic and blocks unauthorised access." },
            { "antivirus", "Antivirus software detects and removes malicious programs." },
            { "vpn", "A VPN encrypts your internet traffic and hides your IP address." },
            { "proxy", "A proxy server acts as an intermediary. It can hide your IP but may not encrypt data." },
            { "https", "HTTPS secures communication between your browser and the website." },
            { "ssl", "SSL/TLS protocols encrypt data in transit. Look for the padlock icon." },
            { "tls", "TLS is the modern successor to SSL. Ensure websites use TLS 1.2 or higher." },
            { "secure browsing", "Always check for HTTPS and avoid suspicious links." },
            { "safe browsing", "Use a modern browser and enable safe browsing features." },
            { "incognito", "Incognito mode only hides local history; it does not make you anonymous online." },
            { "private mode", "Private browsing prevents local storage of history, but your ISP can still see your activity." },
            { "update", "Software updates patch security holes. Enable automatic updates." },
            { "patch", "A patch fixes a specific vulnerability. Apply patches promptly." },
            { "vulnerability", "A vulnerability is a weakness that attackers can exploit." },
            { "exploit", "An exploit is code that takes advantage of a vulnerability." },
            { "zero-day", "A zero-day vulnerability is unknown to the vendor. Use layered security." },
            { "breach", "A data breach exposes sensitive information. Monitor your accounts." },
            { "data leak", "Data leaks can occur accidentally. Be mindful of what you share." },
            { "social engineering", "Social engineering manipulates people into giving up confidential information." },
            { "pretexting", "Pretexting uses a made-up scenario to obtain info. Verify identities." },
            { "baiting", "Baiting offers something enticing to infect your device. Don't plug in unknown USB drives." },
            { "shoulder surfing", "Shoulder surfing is looking over someone's shoulder to steal passwords. Use a privacy screen." },
            { "dumpster diving", "Shred sensitive documents before discarding them." },
            { "cyber hygiene", "Good cyber hygiene includes regular updates, strong passwords, and backups." },
            { "backup", "Follow the 3-2-1 backup rule: 3 copies, 2 different media, 1 offsite." },
            { "incident response", "Have a plan for responding to cyber incidents." },
            { "cia triad", "Confidentiality, Integrity, Availability – the three pillars of information security." }
        };

        public string GetResponse(string userInput, string userName)
        {
            string lowerInput = userInput.ToLower().Trim();

            
            foreach (var pattern in basicResponses.Keys)
            {
                if (lowerInput.Contains(pattern))
                {
                    return basicResponses[pattern];
                }
            }

            
            var sortedCyberKeys = cyberResponses.Keys.OrderByDescending(k => k.Length);
            foreach (var keyword in sortedCyberKeys)
            {
                if (lowerInput.Contains(keyword))
                {
                    return cyberResponses[keyword];
                }
            }

            
            return "I didn't quite understand that. Could you rephrase? I'm still learning about cybersecurity. " +
                   "Try asking about 'password', 'phishing', 'malware', or 'safe browsing'.";
        }
    }
}
