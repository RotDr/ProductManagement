namespace ProductManagement.Helpers;

public class TokenChecker
{
    private static readonly string[] TechnologyKeywords ={
        "tech", "smart", "digital", "electronic", "electronics", "device",
        "wifi", "wi-fi", "internet", "bluetooth", "wireless", "nfc",
        "usb", "type-c", "lightning", "charger", "charging", "cable",
        "battery", "powerbank", "power bank", "power supply", "adapter",
        "headphones", "earbuds", "earphones", "headset", "speaker",
        "soundbar", "subwoofer", "audio", "stereo",

        "laptop", "notebook", "ultrabook", "desktop", "computer", "pc",
        "monitor", "screen", "display", "keyboard", "mouse", "trackpad",
        "webcam", "microphone",

        "gaming", "console", "playstation", "xbox", "nintendo", "vr",
        "virtual reality", "controller", "joystick",

        "camera", "dslr", "mirrorless", "action cam", "gopro",
        "security camera", "surveillance",

        "drone", "quadcopter", "fpv",

        "tablet", "ipad", "android tablet",
        "smartphone", "phone", "mobile", "cellphone",

        "tv", "television", "oled", "led", "qled", "uhd", "4k", "8k",
        "hdmi", "displayport", "vga",

        "ssd", "hard drive", "hdd", "nvme", "storage", "memory", "ram",
        "processor", "cpu", "gpu", "graphics card", "motherboard",
        "router", "modem", "network",

        "projector", "laser projector",

        "smartwatch", "fitness tracker", "wearable",

        "robot", "robotic", "ai", "machine learning", "iot",

        "app", "software", "firmware", "program", "cloud"
    };
    private static readonly string[] InappropriateHomeKeywords = {
        "adult", "xxx", "erotic", "porn", "fetish", "nsfw",
        
        "nude", "nudity", "explicit",
        
        "weapon", "gun", "pistol", "rifle", "shotgun", "firearm",
        "knife", "dagger", "blade", "machete", "sword", "crossbow",
        "taser", "stun gun", "explosive", "grenade", "ammo", "bullet",
        "bomb", "firecracker",
        
        "drug", "opioid", "cocaine", "heroin", "meth", "lsd",
        "cannabis", "marijuana", "weed", "hash", "pot",
        "tobacco", "cigarette", "cigar", "vape", "nicotine",
        
        "alcohol", "liquor", "vodka", "whiskey", "beer",
        
        "violent", "violence", "gore", "blood", "bloody", "abuse",
        "assault", "harm",
        
        "racist", "sexist", "hate", "offensive", "profane", "insult",
        
        "lockpick", "lock pick", "hacking", "counterfeit",
        "pirated", "illegal", "unauthorized"
    };

    public static bool HasTechnologywords(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var lower = name.ToLowerInvariant();
        return TechnologyKeywords.Any(keyword => lower.Contains(keyword));
    }
    public static bool BeAppropriateForHome(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return true;

        var lower = name.ToLowerInvariant();
        return !InappropriateHomeKeywords.Any(keyword => lower.Contains(keyword));
    }
}