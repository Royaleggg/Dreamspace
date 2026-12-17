using System;
using UnityEngine;

namespace Dreamspace.Player
{
    [Serializable]
    public sealed class Traveler
    {
        public string name = "Ari";
        public int race, school, frame, style = 1, scar, beard;
        public int shape, paint, pigment = 4, element, outfit;
        public float tone = .5f;
        public int skin = 2, hair = 1, iris = 2, coat = 0, trim = 0;
        public float size=.5f, build=.5f, ears=.5f, chin=.5f, eyes=.5f, span=.5f, nose=.5f, brow=.5f, mouth=.5f;
        public float Height => (race switch { 1=>1.85f, 2=>1.35f, 3=>2.10f, 4=>1.80f, 5=>1.8f, 6=>1.95f, _=>1.75f }) * (.9f+.2f*size);
        public float Width => (.84f+.32f*build)*(frame==0 ? 1f : frame==1 ? .91f : 1.09f)*(race==2 ? 1.24f : 1f);
        public float Speed => race == 1 || school == 5 ? 4.35f : 3.85f;
        public float Jump => race==4 || school==7 ? 1.45f : 1.12f;

        public static string[] Races => new[]{"Human","Elf","Dwarf","Dragonkin","Lizardfolk","Half-Elf","Orc"};
        public static string[] Schools => new[]{"Summoner","Runesmith","Healer","Warrior","Mage","Rogue","Knight","Ranger","Berserker","Bard"};
        public static string[] Traits => new[]{"Versatility","Fleet of foot","Compact build","Dragon blood","High jump","Dual heritage","Powerful build"};
        public static string[] Gifts => new[]{"Astral Bond","Rune Matrix","Restoration","Rupture","Living Flame","Fleet of foot","Bulwark","High jump","Fury","Song of the Spheres"};
        public static int[] Tones => new[]{0xffdec4,0xeeba93,0xc88152,0x995735,0x63321f,0x387c71,0x84a255,0x697e9b,0xb85e4c,0xb093c4};
        public static int[] Dyes => new[]{0x171c2a,0x472737,0x7a4128,0xb3532f,0xe2ab59,0xf9e7c7,0xc4d8ec,0x39678b,0x19665e,0x885479};
        public static int[] Cloth => new[]{0xad2933,0x176d68,0x394579,0x754491,0xb4572b,0x292339,0x375339,0x8f3b60,0x30618c,0xc6b39a};
        public static int[] Metal => new[]{0xffc667,0xaecbd9,0xfff0ce,0xf0a076,0x79f8e1,0xe68880,0xb396ee,0x82b6ee,0x98c36e,0xb8a293};
        public static int[] Irises => new[]{0x74482e,0x4279bb,0x289e8d,0xc87829,0x58636f,0x96c258,0xac4f97,0xe45447,0xa6a2ff,0x79e4e9};
        public static string[] Elements => new[]{"Fire","Frost","Lightning"};
        public static int[] Scales => new[]{0xda552e,0x6acddc,0x9963d6};

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(name)) name = "Ari";
            name = name.Trim().Replace("<","").Replace(">","").Replace("\n","").Replace("\r","");
            if (name.Length > 20) name=name.Substring(0,20);
            if (name.Length > 0 && char.IsHighSurrogate(name[name.Length-1])) name=name.Substring(0,name.Length-1);
            if (name.Length == 0) name = "Ari";
            ValidateAppearance();
        }
        internal void ValidateAppearance()
        {
            race=Mathf.Clamp(race,0,6); school=Mathf.Clamp(school,0,9);
            shape=Mathf.Clamp(shape,0,3);paint=Mathf.Clamp(paint,0,3);
            pigment=Mathf.Clamp(pigment,0,9);element=Mathf.Clamp(element,0,2);
            outfit=Mathf.Clamp(outfit,0,3);tone=Limit(tone);
            frame=Mathf.Clamp(frame,0,2); style=Mathf.Clamp(style,0,4);
            scar=Mathf.Clamp(scar,0,3); beard=Mathf.Clamp(beard,0,2);
            skin=Mathf.Clamp(skin,0,9);hair=Mathf.Clamp(hair,0,9);iris=Mathf.Clamp(iris,0,9);
            coat=Mathf.Clamp(coat,0,9);trim=Mathf.Clamp(trim,0,9);
            size=Limit(size); build=Limit(build); ears=Limit(ears); chin=Limit(chin);
            eyes=Limit(eyes); span=Limit(span); nose=Limit(nose); brow=Limit(brow); mouth=Limit(mouth);
        }
        static float Limit(float x) => float.IsNaN(x) ? .5f : Mathf.Clamp01(x);
    }
}
