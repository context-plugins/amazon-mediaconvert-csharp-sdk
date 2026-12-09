using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the language of this captions output track. For most captions output formats, the encoder puts this language information in the output captions metadata. If your output captions format is DVB-Sub or Burn in, the encoder uses this language information to choose the font language for rendering the captions text.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageCodeCaptionDescription>))]
public sealed class LanguageCodeCaptionDescription : OpenStringEnum<LanguageCodeCaptionDescription>
{
    private LanguageCodeCaptionDescription(string value) : base(value)
    {
    }

    public static readonly LanguageCodeCaptionDescription Eng = new("ENG");

    public static readonly LanguageCodeCaptionDescription Spa = new("SPA");

    public static readonly LanguageCodeCaptionDescription Fra = new("FRA");

    public static readonly LanguageCodeCaptionDescription Deu = new("DEU");

    public static readonly LanguageCodeCaptionDescription Ger = new("GER");

    public static readonly LanguageCodeCaptionDescription Zho = new("ZHO");

    public static readonly LanguageCodeCaptionDescription Ara = new("ARA");

    public static readonly LanguageCodeCaptionDescription Hin = new("HIN");

    public static readonly LanguageCodeCaptionDescription Jpn = new("JPN");

    public static readonly LanguageCodeCaptionDescription Rus = new("RUS");

    public static readonly LanguageCodeCaptionDescription Por = new("POR");

    public static readonly LanguageCodeCaptionDescription Ita = new("ITA");

    public static readonly LanguageCodeCaptionDescription Urd = new("URD");

    public static readonly LanguageCodeCaptionDescription Vie = new("VIE");

    public static readonly LanguageCodeCaptionDescription Kor = new("KOR");

    public static readonly LanguageCodeCaptionDescription Pan = new("PAN");

    public static readonly LanguageCodeCaptionDescription Abk = new("ABK");

    public static readonly LanguageCodeCaptionDescription Aar = new("AAR");

    public static readonly LanguageCodeCaptionDescription Afr = new("AFR");

    public static readonly LanguageCodeCaptionDescription Aka = new("AKA");

    public static readonly LanguageCodeCaptionDescription Sqi = new("SQI");

    public static readonly LanguageCodeCaptionDescription Amh = new("AMH");

    public static readonly LanguageCodeCaptionDescription Arg = new("ARG");

    public static readonly LanguageCodeCaptionDescription Hye = new("HYE");

    public static readonly LanguageCodeCaptionDescription Asm = new("ASM");

    public static readonly LanguageCodeCaptionDescription Ava = new("AVA");

    public static readonly LanguageCodeCaptionDescription Ave = new("AVE");

    public static readonly LanguageCodeCaptionDescription Aym = new("AYM");

    public static readonly LanguageCodeCaptionDescription Aze = new("AZE");

    public static readonly LanguageCodeCaptionDescription Bam = new("BAM");

    public static readonly LanguageCodeCaptionDescription Bak = new("BAK");

    public static readonly LanguageCodeCaptionDescription Eus = new("EUS");

    public static readonly LanguageCodeCaptionDescription Bel = new("BEL");

    public static readonly LanguageCodeCaptionDescription Ben = new("BEN");

    public static readonly LanguageCodeCaptionDescription Bih = new("BIH");

    public static readonly LanguageCodeCaptionDescription Bis = new("BIS");

    public static readonly LanguageCodeCaptionDescription Bos = new("BOS");

    public static readonly LanguageCodeCaptionDescription Bre = new("BRE");

    public static readonly LanguageCodeCaptionDescription Bul = new("BUL");

    public static readonly LanguageCodeCaptionDescription Mya = new("MYA");

    public static readonly LanguageCodeCaptionDescription Cat = new("CAT");

    public static readonly LanguageCodeCaptionDescription Khm = new("KHM");

    public static readonly LanguageCodeCaptionDescription Cha = new("CHA");

    public static readonly LanguageCodeCaptionDescription Che = new("CHE");

    public static readonly LanguageCodeCaptionDescription Nya = new("NYA");

    public static readonly LanguageCodeCaptionDescription Chu = new("CHU");

    public static readonly LanguageCodeCaptionDescription Chv = new("CHV");

    public static readonly LanguageCodeCaptionDescription Cor = new("COR");

    public static readonly LanguageCodeCaptionDescription Cos = new("COS");

    public static readonly LanguageCodeCaptionDescription Cre = new("CRE");

    public static readonly LanguageCodeCaptionDescription Hrv = new("HRV");

    public static readonly LanguageCodeCaptionDescription Ces = new("CES");

    public static readonly LanguageCodeCaptionDescription Dan = new("DAN");

    public static readonly LanguageCodeCaptionDescription Div = new("DIV");

    public static readonly LanguageCodeCaptionDescription Nld = new("NLD");

    public static readonly LanguageCodeCaptionDescription Dzo = new("DZO");

    public static readonly LanguageCodeCaptionDescription Enm = new("ENM");

    public static readonly LanguageCodeCaptionDescription Epo = new("EPO");

    public static readonly LanguageCodeCaptionDescription Est = new("EST");

    public static readonly LanguageCodeCaptionDescription Ewe = new("EWE");

    public static readonly LanguageCodeCaptionDescription Fao = new("FAO");

    public static readonly LanguageCodeCaptionDescription Fij = new("FIJ");

    public static readonly LanguageCodeCaptionDescription Fin = new("FIN");

    public static readonly LanguageCodeCaptionDescription Frm = new("FRM");

    public static readonly LanguageCodeCaptionDescription Ful = new("FUL");

    public static readonly LanguageCodeCaptionDescription Gla = new("GLA");

    public static readonly LanguageCodeCaptionDescription Glg = new("GLG");

    public static readonly LanguageCodeCaptionDescription Lug = new("LUG");

    public static readonly LanguageCodeCaptionDescription Kat = new("KAT");

    public static readonly LanguageCodeCaptionDescription Ell = new("ELL");

    public static readonly LanguageCodeCaptionDescription Grn = new("GRN");

    public static readonly LanguageCodeCaptionDescription Guj = new("GUJ");

    public static readonly LanguageCodeCaptionDescription Hat = new("HAT");

    public static readonly LanguageCodeCaptionDescription Hau = new("HAU");

    public static readonly LanguageCodeCaptionDescription Heb = new("HEB");

    public static readonly LanguageCodeCaptionDescription Her = new("HER");

    public static readonly LanguageCodeCaptionDescription Hmo = new("HMO");

    public static readonly LanguageCodeCaptionDescription Hun = new("HUN");

    public static readonly LanguageCodeCaptionDescription Isl = new("ISL");

    public static readonly LanguageCodeCaptionDescription Ido = new("IDO");

    public static readonly LanguageCodeCaptionDescription Ibo = new("IBO");

    public static readonly LanguageCodeCaptionDescription Ind = new("IND");

    public static readonly LanguageCodeCaptionDescription Ina = new("INA");

    public static readonly LanguageCodeCaptionDescription Ile = new("ILE");

    public static readonly LanguageCodeCaptionDescription Iku = new("IKU");

    public static readonly LanguageCodeCaptionDescription Ipk = new("IPK");

    public static readonly LanguageCodeCaptionDescription Gle = new("GLE");

    public static readonly LanguageCodeCaptionDescription Jav = new("JAV");

    public static readonly LanguageCodeCaptionDescription Kal = new("KAL");

    public static readonly LanguageCodeCaptionDescription Kan = new("KAN");

    public static readonly LanguageCodeCaptionDescription Kau = new("KAU");

    public static readonly LanguageCodeCaptionDescription Kas = new("KAS");

    public static readonly LanguageCodeCaptionDescription Kaz = new("KAZ");

    public static readonly LanguageCodeCaptionDescription Kik = new("KIK");

    public static readonly LanguageCodeCaptionDescription Kin = new("KIN");

    public static readonly LanguageCodeCaptionDescription Kir = new("KIR");

    public static readonly LanguageCodeCaptionDescription Kom = new("KOM");

    public static readonly LanguageCodeCaptionDescription Kon = new("KON");

    public static readonly LanguageCodeCaptionDescription Kua = new("KUA");

    public static readonly LanguageCodeCaptionDescription Kur = new("KUR");

    public static readonly LanguageCodeCaptionDescription Lao = new("LAO");

    public static readonly LanguageCodeCaptionDescription Lat = new("LAT");

    public static readonly LanguageCodeCaptionDescription Lav = new("LAV");

    public static readonly LanguageCodeCaptionDescription Lim = new("LIM");

    public static readonly LanguageCodeCaptionDescription Lin = new("LIN");

    public static readonly LanguageCodeCaptionDescription Lit = new("LIT");

    public static readonly LanguageCodeCaptionDescription Lub = new("LUB");

    public static readonly LanguageCodeCaptionDescription Ltz = new("LTZ");

    public static readonly LanguageCodeCaptionDescription Mkd = new("MKD");

    public static readonly LanguageCodeCaptionDescription Mlg = new("MLG");

    public static readonly LanguageCodeCaptionDescription Msa = new("MSA");

    public static readonly LanguageCodeCaptionDescription Mal = new("MAL");

    public static readonly LanguageCodeCaptionDescription Mlt = new("MLT");

    public static readonly LanguageCodeCaptionDescription Glv = new("GLV");

    public static readonly LanguageCodeCaptionDescription Mri = new("MRI");

    public static readonly LanguageCodeCaptionDescription Mar = new("MAR");

    public static readonly LanguageCodeCaptionDescription Mah = new("MAH");

    public static readonly LanguageCodeCaptionDescription Mon = new("MON");

    public static readonly LanguageCodeCaptionDescription Nau = new("NAU");

    public static readonly LanguageCodeCaptionDescription Nav = new("NAV");

    public static readonly LanguageCodeCaptionDescription Nde = new("NDE");

    public static readonly LanguageCodeCaptionDescription Nbl = new("NBL");

    public static readonly LanguageCodeCaptionDescription Ndo = new("NDO");

    public static readonly LanguageCodeCaptionDescription Nep = new("NEP");

    public static readonly LanguageCodeCaptionDescription Sme = new("SME");

    public static readonly LanguageCodeCaptionDescription Nor = new("NOR");

    public static readonly LanguageCodeCaptionDescription Nob = new("NOB");

    public static readonly LanguageCodeCaptionDescription Nno = new("NNO");

    public static readonly LanguageCodeCaptionDescription Oci = new("OCI");

    public static readonly LanguageCodeCaptionDescription Oji = new("OJI");

    public static readonly LanguageCodeCaptionDescription Ori = new("ORI");

    public static readonly LanguageCodeCaptionDescription Orm = new("ORM");

    public static readonly LanguageCodeCaptionDescription Oss = new("OSS");

    public static readonly LanguageCodeCaptionDescription Pli = new("PLI");

    public static readonly LanguageCodeCaptionDescription Fas = new("FAS");

    public static readonly LanguageCodeCaptionDescription Pol = new("POL");

    public static readonly LanguageCodeCaptionDescription Pus = new("PUS");

    public static readonly LanguageCodeCaptionDescription Que = new("QUE");

    public static readonly LanguageCodeCaptionDescription Qaa = new("QAA");

    public static readonly LanguageCodeCaptionDescription Ron = new("RON");

    public static readonly LanguageCodeCaptionDescription Roh = new("ROH");

    public static readonly LanguageCodeCaptionDescription Run = new("RUN");

    public static readonly LanguageCodeCaptionDescription Smo = new("SMO");

    public static readonly LanguageCodeCaptionDescription Sag = new("SAG");

    public static readonly LanguageCodeCaptionDescription San = new("SAN");

    public static readonly LanguageCodeCaptionDescription Srd = new("SRD");

    public static readonly LanguageCodeCaptionDescription Srb = new("SRB");

    public static readonly LanguageCodeCaptionDescription Sna = new("SNA");

    public static readonly LanguageCodeCaptionDescription Iii = new("III");

    public static readonly LanguageCodeCaptionDescription Snd = new("SND");

    public static readonly LanguageCodeCaptionDescription Sin = new("SIN");

    public static readonly LanguageCodeCaptionDescription Slk = new("SLK");

    public static readonly LanguageCodeCaptionDescription Slv = new("SLV");

    public static readonly LanguageCodeCaptionDescription Som = new("SOM");

    public static readonly LanguageCodeCaptionDescription Sot = new("SOT");

    public static readonly LanguageCodeCaptionDescription Sun = new("SUN");

    public static readonly LanguageCodeCaptionDescription Swa = new("SWA");

    public static readonly LanguageCodeCaptionDescription Ssw = new("SSW");

    public static readonly LanguageCodeCaptionDescription Swe = new("SWE");

    public static readonly LanguageCodeCaptionDescription Tgl = new("TGL");

    public static readonly LanguageCodeCaptionDescription Tah = new("TAH");

    public static readonly LanguageCodeCaptionDescription Tgk = new("TGK");

    public static readonly LanguageCodeCaptionDescription Tam = new("TAM");

    public static readonly LanguageCodeCaptionDescription Tat = new("TAT");

    public static readonly LanguageCodeCaptionDescription Tel = new("TEL");

    public static readonly LanguageCodeCaptionDescription Tha = new("THA");

    public static readonly LanguageCodeCaptionDescription Bod = new("BOD");

    public static readonly LanguageCodeCaptionDescription Tir = new("TIR");

    public static readonly LanguageCodeCaptionDescription Ton = new("TON");

    public static readonly LanguageCodeCaptionDescription Tso = new("TSO");

    public static readonly LanguageCodeCaptionDescription Tsn = new("TSN");

    public static readonly LanguageCodeCaptionDescription Tur = new("TUR");

    public static readonly LanguageCodeCaptionDescription Tuk = new("TUK");

    public static readonly LanguageCodeCaptionDescription Twi = new("TWI");

    public static readonly LanguageCodeCaptionDescription Uig = new("UIG");

    public static readonly LanguageCodeCaptionDescription Ukr = new("UKR");

    public static readonly LanguageCodeCaptionDescription Uzb = new("UZB");

    public static readonly LanguageCodeCaptionDescription Ven = new("VEN");

    public static readonly LanguageCodeCaptionDescription Vol = new("VOL");

    public static readonly LanguageCodeCaptionDescription Wln = new("WLN");

    public static readonly LanguageCodeCaptionDescription Cym = new("CYM");

    public static readonly LanguageCodeCaptionDescription Fry = new("FRY");

    public static readonly LanguageCodeCaptionDescription Wol = new("WOL");

    public static readonly LanguageCodeCaptionDescription Xho = new("XHO");

    public static readonly LanguageCodeCaptionDescription Yid = new("YID");

    public static readonly LanguageCodeCaptionDescription Yor = new("YOR");

    public static readonly LanguageCodeCaptionDescription Zha = new("ZHA");

    public static readonly LanguageCodeCaptionDescription Zul = new("ZUL");

    public static readonly LanguageCodeCaptionDescription Orj = new("ORJ");

    public static readonly LanguageCodeCaptionDescription Qpc = new("QPC");

    public static readonly LanguageCodeCaptionDescription Tng = new("TNG");

    public static readonly LanguageCodeCaptionDescription Srp = new("SRP");

    public TResult Match<TResult>(Func<TResult> onEng,
        Func<TResult> onSpa,
        Func<TResult> onFra,
        Func<TResult> onDeu,
        Func<TResult> onGer,
        Func<TResult> onZho,
        Func<TResult> onAra,
        Func<TResult> onHin,
        Func<TResult> onJpn,
        Func<TResult> onRus,
        Func<TResult> onPor,
        Func<TResult> onIta,
        Func<TResult> onUrd,
        Func<TResult> onVie,
        Func<TResult> onKor,
        Func<TResult> onPan,
        Func<TResult> onAbk,
        Func<TResult> onAar,
        Func<TResult> onAfr,
        Func<TResult> onAka,
        Func<TResult> onSqi,
        Func<TResult> onAmh,
        Func<TResult> onArg,
        Func<TResult> onHye,
        Func<TResult> onAsm,
        Func<TResult> onAva,
        Func<TResult> onAve,
        Func<TResult> onAym,
        Func<TResult> onAze,
        Func<TResult> onBam,
        Func<TResult> onBak,
        Func<TResult> onEus,
        Func<TResult> onBel,
        Func<TResult> onBen,
        Func<TResult> onBih,
        Func<TResult> onBis,
        Func<TResult> onBos,
        Func<TResult> onBre,
        Func<TResult> onBul,
        Func<TResult> onMya,
        Func<TResult> onCat,
        Func<TResult> onKhm,
        Func<TResult> onCha,
        Func<TResult> onChe,
        Func<TResult> onNya,
        Func<TResult> onChu,
        Func<TResult> onChv,
        Func<TResult> onCor,
        Func<TResult> onCos,
        Func<TResult> onCre,
        Func<TResult> onHrv,
        Func<TResult> onCes,
        Func<TResult> onDan,
        Func<TResult> onDiv,
        Func<TResult> onNld,
        Func<TResult> onDzo,
        Func<TResult> onEnm,
        Func<TResult> onEpo,
        Func<TResult> onEst,
        Func<TResult> onEwe,
        Func<TResult> onFao,
        Func<TResult> onFij,
        Func<TResult> onFin,
        Func<TResult> onFrm,
        Func<TResult> onFul,
        Func<TResult> onGla,
        Func<TResult> onGlg,
        Func<TResult> onLug,
        Func<TResult> onKat,
        Func<TResult> onEll,
        Func<TResult> onGrn,
        Func<TResult> onGuj,
        Func<TResult> onHat,
        Func<TResult> onHau,
        Func<TResult> onHeb,
        Func<TResult> onHer,
        Func<TResult> onHmo,
        Func<TResult> onHun,
        Func<TResult> onIsl,
        Func<TResult> onIdo,
        Func<TResult> onIbo,
        Func<TResult> onInd,
        Func<TResult> onIna,
        Func<TResult> onIle,
        Func<TResult> onIku,
        Func<TResult> onIpk,
        Func<TResult> onGle,
        Func<TResult> onJav,
        Func<TResult> onKal,
        Func<TResult> onKan,
        Func<TResult> onKau,
        Func<TResult> onKas,
        Func<TResult> onKaz,
        Func<TResult> onKik,
        Func<TResult> onKin,
        Func<TResult> onKir,
        Func<TResult> onKom,
        Func<TResult> onKon,
        Func<TResult> onKua,
        Func<TResult> onKur,
        Func<TResult> onLao,
        Func<TResult> onLat,
        Func<TResult> onLav,
        Func<TResult> onLim,
        Func<TResult> onLin,
        Func<TResult> onLit,
        Func<TResult> onLub,
        Func<TResult> onLtz,
        Func<TResult> onMkd,
        Func<TResult> onMlg,
        Func<TResult> onMsa,
        Func<TResult> onMal,
        Func<TResult> onMlt,
        Func<TResult> onGlv,
        Func<TResult> onMri,
        Func<TResult> onMar,
        Func<TResult> onMah,
        Func<TResult> onMon,
        Func<TResult> onNau,
        Func<TResult> onNav,
        Func<TResult> onNde,
        Func<TResult> onNbl,
        Func<TResult> onNdo,
        Func<TResult> onNep,
        Func<TResult> onSme,
        Func<TResult> onNor,
        Func<TResult> onNob,
        Func<TResult> onNno,
        Func<TResult> onOci,
        Func<TResult> onOji,
        Func<TResult> onOri,
        Func<TResult> onOrm,
        Func<TResult> onOss,
        Func<TResult> onPli,
        Func<TResult> onFas,
        Func<TResult> onPol,
        Func<TResult> onPus,
        Func<TResult> onQue,
        Func<TResult> onQaa,
        Func<TResult> onRon,
        Func<TResult> onRoh,
        Func<TResult> onRun,
        Func<TResult> onSmo,
        Func<TResult> onSag,
        Func<TResult> onSan,
        Func<TResult> onSrd,
        Func<TResult> onSrb,
        Func<TResult> onSna,
        Func<TResult> onIii,
        Func<TResult> onSnd,
        Func<TResult> onSin,
        Func<TResult> onSlk,
        Func<TResult> onSlv,
        Func<TResult> onSom,
        Func<TResult> onSot,
        Func<TResult> onSun,
        Func<TResult> onSwa,
        Func<TResult> onSsw,
        Func<TResult> onSwe,
        Func<TResult> onTgl,
        Func<TResult> onTah,
        Func<TResult> onTgk,
        Func<TResult> onTam,
        Func<TResult> onTat,
        Func<TResult> onTel,
        Func<TResult> onTha,
        Func<TResult> onBod,
        Func<TResult> onTir,
        Func<TResult> onTon,
        Func<TResult> onTso,
        Func<TResult> onTsn,
        Func<TResult> onTur,
        Func<TResult> onTuk,
        Func<TResult> onTwi,
        Func<TResult> onUig,
        Func<TResult> onUkr,
        Func<TResult> onUzb,
        Func<TResult> onVen,
        Func<TResult> onVol,
        Func<TResult> onWln,
        Func<TResult> onCym,
        Func<TResult> onFry,
        Func<TResult> onWol,
        Func<TResult> onXho,
        Func<TResult> onYid,
        Func<TResult> onYor,
        Func<TResult> onZha,
        Func<TResult> onZul,
        Func<TResult> onOrj,
        Func<TResult> onQpc,
        Func<TResult> onTng,
        Func<TResult> onSrp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eng => onEng(),
            _ when this == Spa => onSpa(),
            _ when this == Fra => onFra(),
            _ when this == Deu => onDeu(),
            _ when this == Ger => onGer(),
            _ when this == Zho => onZho(),
            _ when this == Ara => onAra(),
            _ when this == Hin => onHin(),
            _ when this == Jpn => onJpn(),
            _ when this == Rus => onRus(),
            _ when this == Por => onPor(),
            _ when this == Ita => onIta(),
            _ when this == Urd => onUrd(),
            _ when this == Vie => onVie(),
            _ when this == Kor => onKor(),
            _ when this == Pan => onPan(),
            _ when this == Abk => onAbk(),
            _ when this == Aar => onAar(),
            _ when this == Afr => onAfr(),
            _ when this == Aka => onAka(),
            _ when this == Sqi => onSqi(),
            _ when this == Amh => onAmh(),
            _ when this == Arg => onArg(),
            _ when this == Hye => onHye(),
            _ when this == Asm => onAsm(),
            _ when this == Ava => onAva(),
            _ when this == Ave => onAve(),
            _ when this == Aym => onAym(),
            _ when this == Aze => onAze(),
            _ when this == Bam => onBam(),
            _ when this == Bak => onBak(),
            _ when this == Eus => onEus(),
            _ when this == Bel => onBel(),
            _ when this == Ben => onBen(),
            _ when this == Bih => onBih(),
            _ when this == Bis => onBis(),
            _ when this == Bos => onBos(),
            _ when this == Bre => onBre(),
            _ when this == Bul => onBul(),
            _ when this == Mya => onMya(),
            _ when this == Cat => onCat(),
            _ when this == Khm => onKhm(),
            _ when this == Cha => onCha(),
            _ when this == Che => onChe(),
            _ when this == Nya => onNya(),
            _ when this == Chu => onChu(),
            _ when this == Chv => onChv(),
            _ when this == Cor => onCor(),
            _ when this == Cos => onCos(),
            _ when this == Cre => onCre(),
            _ when this == Hrv => onHrv(),
            _ when this == Ces => onCes(),
            _ when this == Dan => onDan(),
            _ when this == Div => onDiv(),
            _ when this == Nld => onNld(),
            _ when this == Dzo => onDzo(),
            _ when this == Enm => onEnm(),
            _ when this == Epo => onEpo(),
            _ when this == Est => onEst(),
            _ when this == Ewe => onEwe(),
            _ when this == Fao => onFao(),
            _ when this == Fij => onFij(),
            _ when this == Fin => onFin(),
            _ when this == Frm => onFrm(),
            _ when this == Ful => onFul(),
            _ when this == Gla => onGla(),
            _ when this == Glg => onGlg(),
            _ when this == Lug => onLug(),
            _ when this == Kat => onKat(),
            _ when this == Ell => onEll(),
            _ when this == Grn => onGrn(),
            _ when this == Guj => onGuj(),
            _ when this == Hat => onHat(),
            _ when this == Hau => onHau(),
            _ when this == Heb => onHeb(),
            _ when this == Her => onHer(),
            _ when this == Hmo => onHmo(),
            _ when this == Hun => onHun(),
            _ when this == Isl => onIsl(),
            _ when this == Ido => onIdo(),
            _ when this == Ibo => onIbo(),
            _ when this == Ind => onInd(),
            _ when this == Ina => onIna(),
            _ when this == Ile => onIle(),
            _ when this == Iku => onIku(),
            _ when this == Ipk => onIpk(),
            _ when this == Gle => onGle(),
            _ when this == Jav => onJav(),
            _ when this == Kal => onKal(),
            _ when this == Kan => onKan(),
            _ when this == Kau => onKau(),
            _ when this == Kas => onKas(),
            _ when this == Kaz => onKaz(),
            _ when this == Kik => onKik(),
            _ when this == Kin => onKin(),
            _ when this == Kir => onKir(),
            _ when this == Kom => onKom(),
            _ when this == Kon => onKon(),
            _ when this == Kua => onKua(),
            _ when this == Kur => onKur(),
            _ when this == Lao => onLao(),
            _ when this == Lat => onLat(),
            _ when this == Lav => onLav(),
            _ when this == Lim => onLim(),
            _ when this == Lin => onLin(),
            _ when this == Lit => onLit(),
            _ when this == Lub => onLub(),
            _ when this == Ltz => onLtz(),
            _ when this == Mkd => onMkd(),
            _ when this == Mlg => onMlg(),
            _ when this == Msa => onMsa(),
            _ when this == Mal => onMal(),
            _ when this == Mlt => onMlt(),
            _ when this == Glv => onGlv(),
            _ when this == Mri => onMri(),
            _ when this == Mar => onMar(),
            _ when this == Mah => onMah(),
            _ when this == Mon => onMon(),
            _ when this == Nau => onNau(),
            _ when this == Nav => onNav(),
            _ when this == Nde => onNde(),
            _ when this == Nbl => onNbl(),
            _ when this == Ndo => onNdo(),
            _ when this == Nep => onNep(),
            _ when this == Sme => onSme(),
            _ when this == Nor => onNor(),
            _ when this == Nob => onNob(),
            _ when this == Nno => onNno(),
            _ when this == Oci => onOci(),
            _ when this == Oji => onOji(),
            _ when this == Ori => onOri(),
            _ when this == Orm => onOrm(),
            _ when this == Oss => onOss(),
            _ when this == Pli => onPli(),
            _ when this == Fas => onFas(),
            _ when this == Pol => onPol(),
            _ when this == Pus => onPus(),
            _ when this == Que => onQue(),
            _ when this == Qaa => onQaa(),
            _ when this == Ron => onRon(),
            _ when this == Roh => onRoh(),
            _ when this == Run => onRun(),
            _ when this == Smo => onSmo(),
            _ when this == Sag => onSag(),
            _ when this == San => onSan(),
            _ when this == Srd => onSrd(),
            _ when this == Srb => onSrb(),
            _ when this == Sna => onSna(),
            _ when this == Iii => onIii(),
            _ when this == Snd => onSnd(),
            _ when this == Sin => onSin(),
            _ when this == Slk => onSlk(),
            _ when this == Slv => onSlv(),
            _ when this == Som => onSom(),
            _ when this == Sot => onSot(),
            _ when this == Sun => onSun(),
            _ when this == Swa => onSwa(),
            _ when this == Ssw => onSsw(),
            _ when this == Swe => onSwe(),
            _ when this == Tgl => onTgl(),
            _ when this == Tah => onTah(),
            _ when this == Tgk => onTgk(),
            _ when this == Tam => onTam(),
            _ when this == Tat => onTat(),
            _ when this == Tel => onTel(),
            _ when this == Tha => onTha(),
            _ when this == Bod => onBod(),
            _ when this == Tir => onTir(),
            _ when this == Ton => onTon(),
            _ when this == Tso => onTso(),
            _ when this == Tsn => onTsn(),
            _ when this == Tur => onTur(),
            _ when this == Tuk => onTuk(),
            _ when this == Twi => onTwi(),
            _ when this == Uig => onUig(),
            _ when this == Ukr => onUkr(),
            _ when this == Uzb => onUzb(),
            _ when this == Ven => onVen(),
            _ when this == Vol => onVol(),
            _ when this == Wln => onWln(),
            _ when this == Cym => onCym(),
            _ when this == Fry => onFry(),
            _ when this == Wol => onWol(),
            _ when this == Xho => onXho(),
            _ when this == Yid => onYid(),
            _ when this == Yor => onYor(),
            _ when this == Zha => onZha(),
            _ when this == Zul => onZul(),
            _ when this == Orj => onOrj(),
            _ when this == Qpc => onQpc(),
            _ when this == Tng => onTng(),
            _ when this == Srp => onSrp(),
            _ => otherwise(Value)
        };

    public void Match(Action onEng,
        Action onSpa,
        Action onFra,
        Action onDeu,
        Action onGer,
        Action onZho,
        Action onAra,
        Action onHin,
        Action onJpn,
        Action onRus,
        Action onPor,
        Action onIta,
        Action onUrd,
        Action onVie,
        Action onKor,
        Action onPan,
        Action onAbk,
        Action onAar,
        Action onAfr,
        Action onAka,
        Action onSqi,
        Action onAmh,
        Action onArg,
        Action onHye,
        Action onAsm,
        Action onAva,
        Action onAve,
        Action onAym,
        Action onAze,
        Action onBam,
        Action onBak,
        Action onEus,
        Action onBel,
        Action onBen,
        Action onBih,
        Action onBis,
        Action onBos,
        Action onBre,
        Action onBul,
        Action onMya,
        Action onCat,
        Action onKhm,
        Action onCha,
        Action onChe,
        Action onNya,
        Action onChu,
        Action onChv,
        Action onCor,
        Action onCos,
        Action onCre,
        Action onHrv,
        Action onCes,
        Action onDan,
        Action onDiv,
        Action onNld,
        Action onDzo,
        Action onEnm,
        Action onEpo,
        Action onEst,
        Action onEwe,
        Action onFao,
        Action onFij,
        Action onFin,
        Action onFrm,
        Action onFul,
        Action onGla,
        Action onGlg,
        Action onLug,
        Action onKat,
        Action onEll,
        Action onGrn,
        Action onGuj,
        Action onHat,
        Action onHau,
        Action onHeb,
        Action onHer,
        Action onHmo,
        Action onHun,
        Action onIsl,
        Action onIdo,
        Action onIbo,
        Action onInd,
        Action onIna,
        Action onIle,
        Action onIku,
        Action onIpk,
        Action onGle,
        Action onJav,
        Action onKal,
        Action onKan,
        Action onKau,
        Action onKas,
        Action onKaz,
        Action onKik,
        Action onKin,
        Action onKir,
        Action onKom,
        Action onKon,
        Action onKua,
        Action onKur,
        Action onLao,
        Action onLat,
        Action onLav,
        Action onLim,
        Action onLin,
        Action onLit,
        Action onLub,
        Action onLtz,
        Action onMkd,
        Action onMlg,
        Action onMsa,
        Action onMal,
        Action onMlt,
        Action onGlv,
        Action onMri,
        Action onMar,
        Action onMah,
        Action onMon,
        Action onNau,
        Action onNav,
        Action onNde,
        Action onNbl,
        Action onNdo,
        Action onNep,
        Action onSme,
        Action onNor,
        Action onNob,
        Action onNno,
        Action onOci,
        Action onOji,
        Action onOri,
        Action onOrm,
        Action onOss,
        Action onPli,
        Action onFas,
        Action onPol,
        Action onPus,
        Action onQue,
        Action onQaa,
        Action onRon,
        Action onRoh,
        Action onRun,
        Action onSmo,
        Action onSag,
        Action onSan,
        Action onSrd,
        Action onSrb,
        Action onSna,
        Action onIii,
        Action onSnd,
        Action onSin,
        Action onSlk,
        Action onSlv,
        Action onSom,
        Action onSot,
        Action onSun,
        Action onSwa,
        Action onSsw,
        Action onSwe,
        Action onTgl,
        Action onTah,
        Action onTgk,
        Action onTam,
        Action onTat,
        Action onTel,
        Action onTha,
        Action onBod,
        Action onTir,
        Action onTon,
        Action onTso,
        Action onTsn,
        Action onTur,
        Action onTuk,
        Action onTwi,
        Action onUig,
        Action onUkr,
        Action onUzb,
        Action onVen,
        Action onVol,
        Action onWln,
        Action onCym,
        Action onFry,
        Action onWol,
        Action onXho,
        Action onYid,
        Action onYor,
        Action onZha,
        Action onZul,
        Action onOrj,
        Action onQpc,
        Action onTng,
        Action onSrp,
        Action<string> otherwise)
    {
        if (this == Eng) onEng();
        else if (this == Spa) onSpa();
        else if (this == Fra) onFra();
        else if (this == Deu) onDeu();
        else if (this == Ger) onGer();
        else if (this == Zho) onZho();
        else if (this == Ara) onAra();
        else if (this == Hin) onHin();
        else if (this == Jpn) onJpn();
        else if (this == Rus) onRus();
        else if (this == Por) onPor();
        else if (this == Ita) onIta();
        else if (this == Urd) onUrd();
        else if (this == Vie) onVie();
        else if (this == Kor) onKor();
        else if (this == Pan) onPan();
        else if (this == Abk) onAbk();
        else if (this == Aar) onAar();
        else if (this == Afr) onAfr();
        else if (this == Aka) onAka();
        else if (this == Sqi) onSqi();
        else if (this == Amh) onAmh();
        else if (this == Arg) onArg();
        else if (this == Hye) onHye();
        else if (this == Asm) onAsm();
        else if (this == Ava) onAva();
        else if (this == Ave) onAve();
        else if (this == Aym) onAym();
        else if (this == Aze) onAze();
        else if (this == Bam) onBam();
        else if (this == Bak) onBak();
        else if (this == Eus) onEus();
        else if (this == Bel) onBel();
        else if (this == Ben) onBen();
        else if (this == Bih) onBih();
        else if (this == Bis) onBis();
        else if (this == Bos) onBos();
        else if (this == Bre) onBre();
        else if (this == Bul) onBul();
        else if (this == Mya) onMya();
        else if (this == Cat) onCat();
        else if (this == Khm) onKhm();
        else if (this == Cha) onCha();
        else if (this == Che) onChe();
        else if (this == Nya) onNya();
        else if (this == Chu) onChu();
        else if (this == Chv) onChv();
        else if (this == Cor) onCor();
        else if (this == Cos) onCos();
        else if (this == Cre) onCre();
        else if (this == Hrv) onHrv();
        else if (this == Ces) onCes();
        else if (this == Dan) onDan();
        else if (this == Div) onDiv();
        else if (this == Nld) onNld();
        else if (this == Dzo) onDzo();
        else if (this == Enm) onEnm();
        else if (this == Epo) onEpo();
        else if (this == Est) onEst();
        else if (this == Ewe) onEwe();
        else if (this == Fao) onFao();
        else if (this == Fij) onFij();
        else if (this == Fin) onFin();
        else if (this == Frm) onFrm();
        else if (this == Ful) onFul();
        else if (this == Gla) onGla();
        else if (this == Glg) onGlg();
        else if (this == Lug) onLug();
        else if (this == Kat) onKat();
        else if (this == Ell) onEll();
        else if (this == Grn) onGrn();
        else if (this == Guj) onGuj();
        else if (this == Hat) onHat();
        else if (this == Hau) onHau();
        else if (this == Heb) onHeb();
        else if (this == Her) onHer();
        else if (this == Hmo) onHmo();
        else if (this == Hun) onHun();
        else if (this == Isl) onIsl();
        else if (this == Ido) onIdo();
        else if (this == Ibo) onIbo();
        else if (this == Ind) onInd();
        else if (this == Ina) onIna();
        else if (this == Ile) onIle();
        else if (this == Iku) onIku();
        else if (this == Ipk) onIpk();
        else if (this == Gle) onGle();
        else if (this == Jav) onJav();
        else if (this == Kal) onKal();
        else if (this == Kan) onKan();
        else if (this == Kau) onKau();
        else if (this == Kas) onKas();
        else if (this == Kaz) onKaz();
        else if (this == Kik) onKik();
        else if (this == Kin) onKin();
        else if (this == Kir) onKir();
        else if (this == Kom) onKom();
        else if (this == Kon) onKon();
        else if (this == Kua) onKua();
        else if (this == Kur) onKur();
        else if (this == Lao) onLao();
        else if (this == Lat) onLat();
        else if (this == Lav) onLav();
        else if (this == Lim) onLim();
        else if (this == Lin) onLin();
        else if (this == Lit) onLit();
        else if (this == Lub) onLub();
        else if (this == Ltz) onLtz();
        else if (this == Mkd) onMkd();
        else if (this == Mlg) onMlg();
        else if (this == Msa) onMsa();
        else if (this == Mal) onMal();
        else if (this == Mlt) onMlt();
        else if (this == Glv) onGlv();
        else if (this == Mri) onMri();
        else if (this == Mar) onMar();
        else if (this == Mah) onMah();
        else if (this == Mon) onMon();
        else if (this == Nau) onNau();
        else if (this == Nav) onNav();
        else if (this == Nde) onNde();
        else if (this == Nbl) onNbl();
        else if (this == Ndo) onNdo();
        else if (this == Nep) onNep();
        else if (this == Sme) onSme();
        else if (this == Nor) onNor();
        else if (this == Nob) onNob();
        else if (this == Nno) onNno();
        else if (this == Oci) onOci();
        else if (this == Oji) onOji();
        else if (this == Ori) onOri();
        else if (this == Orm) onOrm();
        else if (this == Oss) onOss();
        else if (this == Pli) onPli();
        else if (this == Fas) onFas();
        else if (this == Pol) onPol();
        else if (this == Pus) onPus();
        else if (this == Que) onQue();
        else if (this == Qaa) onQaa();
        else if (this == Ron) onRon();
        else if (this == Roh) onRoh();
        else if (this == Run) onRun();
        else if (this == Smo) onSmo();
        else if (this == Sag) onSag();
        else if (this == San) onSan();
        else if (this == Srd) onSrd();
        else if (this == Srb) onSrb();
        else if (this == Sna) onSna();
        else if (this == Iii) onIii();
        else if (this == Snd) onSnd();
        else if (this == Sin) onSin();
        else if (this == Slk) onSlk();
        else if (this == Slv) onSlv();
        else if (this == Som) onSom();
        else if (this == Sot) onSot();
        else if (this == Sun) onSun();
        else if (this == Swa) onSwa();
        else if (this == Ssw) onSsw();
        else if (this == Swe) onSwe();
        else if (this == Tgl) onTgl();
        else if (this == Tah) onTah();
        else if (this == Tgk) onTgk();
        else if (this == Tam) onTam();
        else if (this == Tat) onTat();
        else if (this == Tel) onTel();
        else if (this == Tha) onTha();
        else if (this == Bod) onBod();
        else if (this == Tir) onTir();
        else if (this == Ton) onTon();
        else if (this == Tso) onTso();
        else if (this == Tsn) onTsn();
        else if (this == Tur) onTur();
        else if (this == Tuk) onTuk();
        else if (this == Twi) onTwi();
        else if (this == Uig) onUig();
        else if (this == Ukr) onUkr();
        else if (this == Uzb) onUzb();
        else if (this == Ven) onVen();
        else if (this == Vol) onVol();
        else if (this == Wln) onWln();
        else if (this == Cym) onCym();
        else if (this == Fry) onFry();
        else if (this == Wol) onWol();
        else if (this == Xho) onXho();
        else if (this == Yid) onYid();
        else if (this == Yor) onYor();
        else if (this == Zha) onZha();
        else if (this == Zul) onZul();
        else if (this == Orj) onOrj();
        else if (this == Qpc) onQpc();
        else if (this == Tng) onTng();
        else if (this == Srp) onSrp();
        else otherwise(Value);
    }
}
