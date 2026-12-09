using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optionally specify the language, using an ISO 639-2 or ISO 639-3 three-letter code in all capital letters. You can find a list of codes at: https://www.loc.gov/standards/iso639-2/php/code_list.php
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RenditionLanguageCode>))]
public sealed class RenditionLanguageCode : OpenStringEnum<RenditionLanguageCode>
{
    private RenditionLanguageCode(string value) : base(value)
    {
    }

    public static readonly RenditionLanguageCode Eng = new("ENG");

    public static readonly RenditionLanguageCode Spa = new("SPA");

    public static readonly RenditionLanguageCode Fra = new("FRA");

    public static readonly RenditionLanguageCode Deu = new("DEU");

    public static readonly RenditionLanguageCode Ger = new("GER");

    public static readonly RenditionLanguageCode Zho = new("ZHO");

    public static readonly RenditionLanguageCode Ara = new("ARA");

    public static readonly RenditionLanguageCode Hin = new("HIN");

    public static readonly RenditionLanguageCode Jpn = new("JPN");

    public static readonly RenditionLanguageCode Rus = new("RUS");

    public static readonly RenditionLanguageCode Por = new("POR");

    public static readonly RenditionLanguageCode Ita = new("ITA");

    public static readonly RenditionLanguageCode Urd = new("URD");

    public static readonly RenditionLanguageCode Vie = new("VIE");

    public static readonly RenditionLanguageCode Kor = new("KOR");

    public static readonly RenditionLanguageCode Pan = new("PAN");

    public static readonly RenditionLanguageCode Abk = new("ABK");

    public static readonly RenditionLanguageCode Aar = new("AAR");

    public static readonly RenditionLanguageCode Afr = new("AFR");

    public static readonly RenditionLanguageCode Aka = new("AKA");

    public static readonly RenditionLanguageCode Sqi = new("SQI");

    public static readonly RenditionLanguageCode Amh = new("AMH");

    public static readonly RenditionLanguageCode Arg = new("ARG");

    public static readonly RenditionLanguageCode Hye = new("HYE");

    public static readonly RenditionLanguageCode Asm = new("ASM");

    public static readonly RenditionLanguageCode Ava = new("AVA");

    public static readonly RenditionLanguageCode Ave = new("AVE");

    public static readonly RenditionLanguageCode Aym = new("AYM");

    public static readonly RenditionLanguageCode Aze = new("AZE");

    public static readonly RenditionLanguageCode Bam = new("BAM");

    public static readonly RenditionLanguageCode Bak = new("BAK");

    public static readonly RenditionLanguageCode Eus = new("EUS");

    public static readonly RenditionLanguageCode Bel = new("BEL");

    public static readonly RenditionLanguageCode Ben = new("BEN");

    public static readonly RenditionLanguageCode Bih = new("BIH");

    public static readonly RenditionLanguageCode Bis = new("BIS");

    public static readonly RenditionLanguageCode Bos = new("BOS");

    public static readonly RenditionLanguageCode Bre = new("BRE");

    public static readonly RenditionLanguageCode Bul = new("BUL");

    public static readonly RenditionLanguageCode Mya = new("MYA");

    public static readonly RenditionLanguageCode Cat = new("CAT");

    public static readonly RenditionLanguageCode Khm = new("KHM");

    public static readonly RenditionLanguageCode Cha = new("CHA");

    public static readonly RenditionLanguageCode Che = new("CHE");

    public static readonly RenditionLanguageCode Nya = new("NYA");

    public static readonly RenditionLanguageCode Chu = new("CHU");

    public static readonly RenditionLanguageCode Chv = new("CHV");

    public static readonly RenditionLanguageCode Cor = new("COR");

    public static readonly RenditionLanguageCode Cos = new("COS");

    public static readonly RenditionLanguageCode Cre = new("CRE");

    public static readonly RenditionLanguageCode Hrv = new("HRV");

    public static readonly RenditionLanguageCode Ces = new("CES");

    public static readonly RenditionLanguageCode Dan = new("DAN");

    public static readonly RenditionLanguageCode Div = new("DIV");

    public static readonly RenditionLanguageCode Nld = new("NLD");

    public static readonly RenditionLanguageCode Dzo = new("DZO");

    public static readonly RenditionLanguageCode Enm = new("ENM");

    public static readonly RenditionLanguageCode Epo = new("EPO");

    public static readonly RenditionLanguageCode Est = new("EST");

    public static readonly RenditionLanguageCode Ewe = new("EWE");

    public static readonly RenditionLanguageCode Fao = new("FAO");

    public static readonly RenditionLanguageCode Fij = new("FIJ");

    public static readonly RenditionLanguageCode Fin = new("FIN");

    public static readonly RenditionLanguageCode Frm = new("FRM");

    public static readonly RenditionLanguageCode Ful = new("FUL");

    public static readonly RenditionLanguageCode Gla = new("GLA");

    public static readonly RenditionLanguageCode Glg = new("GLG");

    public static readonly RenditionLanguageCode Lug = new("LUG");

    public static readonly RenditionLanguageCode Kat = new("KAT");

    public static readonly RenditionLanguageCode Ell = new("ELL");

    public static readonly RenditionLanguageCode Grn = new("GRN");

    public static readonly RenditionLanguageCode Guj = new("GUJ");

    public static readonly RenditionLanguageCode Hat = new("HAT");

    public static readonly RenditionLanguageCode Hau = new("HAU");

    public static readonly RenditionLanguageCode Heb = new("HEB");

    public static readonly RenditionLanguageCode Her = new("HER");

    public static readonly RenditionLanguageCode Hmo = new("HMO");

    public static readonly RenditionLanguageCode Hun = new("HUN");

    public static readonly RenditionLanguageCode Isl = new("ISL");

    public static readonly RenditionLanguageCode Ido = new("IDO");

    public static readonly RenditionLanguageCode Ibo = new("IBO");

    public static readonly RenditionLanguageCode Ind = new("IND");

    public static readonly RenditionLanguageCode Ina = new("INA");

    public static readonly RenditionLanguageCode Ile = new("ILE");

    public static readonly RenditionLanguageCode Iku = new("IKU");

    public static readonly RenditionLanguageCode Ipk = new("IPK");

    public static readonly RenditionLanguageCode Gle = new("GLE");

    public static readonly RenditionLanguageCode Jav = new("JAV");

    public static readonly RenditionLanguageCode Kal = new("KAL");

    public static readonly RenditionLanguageCode Kan = new("KAN");

    public static readonly RenditionLanguageCode Kau = new("KAU");

    public static readonly RenditionLanguageCode Kas = new("KAS");

    public static readonly RenditionLanguageCode Kaz = new("KAZ");

    public static readonly RenditionLanguageCode Kik = new("KIK");

    public static readonly RenditionLanguageCode Kin = new("KIN");

    public static readonly RenditionLanguageCode Kir = new("KIR");

    public static readonly RenditionLanguageCode Kom = new("KOM");

    public static readonly RenditionLanguageCode Kon = new("KON");

    public static readonly RenditionLanguageCode Kua = new("KUA");

    public static readonly RenditionLanguageCode Kur = new("KUR");

    public static readonly RenditionLanguageCode Lao = new("LAO");

    public static readonly RenditionLanguageCode Lat = new("LAT");

    public static readonly RenditionLanguageCode Lav = new("LAV");

    public static readonly RenditionLanguageCode Lim = new("LIM");

    public static readonly RenditionLanguageCode Lin = new("LIN");

    public static readonly RenditionLanguageCode Lit = new("LIT");

    public static readonly RenditionLanguageCode Lub = new("LUB");

    public static readonly RenditionLanguageCode Ltz = new("LTZ");

    public static readonly RenditionLanguageCode Mkd = new("MKD");

    public static readonly RenditionLanguageCode Mlg = new("MLG");

    public static readonly RenditionLanguageCode Msa = new("MSA");

    public static readonly RenditionLanguageCode Mal = new("MAL");

    public static readonly RenditionLanguageCode Mlt = new("MLT");

    public static readonly RenditionLanguageCode Glv = new("GLV");

    public static readonly RenditionLanguageCode Mri = new("MRI");

    public static readonly RenditionLanguageCode Mar = new("MAR");

    public static readonly RenditionLanguageCode Mah = new("MAH");

    public static readonly RenditionLanguageCode Mon = new("MON");

    public static readonly RenditionLanguageCode Nau = new("NAU");

    public static readonly RenditionLanguageCode Nav = new("NAV");

    public static readonly RenditionLanguageCode Nde = new("NDE");

    public static readonly RenditionLanguageCode Nbl = new("NBL");

    public static readonly RenditionLanguageCode Ndo = new("NDO");

    public static readonly RenditionLanguageCode Nep = new("NEP");

    public static readonly RenditionLanguageCode Sme = new("SME");

    public static readonly RenditionLanguageCode Nor = new("NOR");

    public static readonly RenditionLanguageCode Nob = new("NOB");

    public static readonly RenditionLanguageCode Nno = new("NNO");

    public static readonly RenditionLanguageCode Oci = new("OCI");

    public static readonly RenditionLanguageCode Oji = new("OJI");

    public static readonly RenditionLanguageCode Ori = new("ORI");

    public static readonly RenditionLanguageCode Orm = new("ORM");

    public static readonly RenditionLanguageCode Oss = new("OSS");

    public static readonly RenditionLanguageCode Pli = new("PLI");

    public static readonly RenditionLanguageCode Fas = new("FAS");

    public static readonly RenditionLanguageCode Pol = new("POL");

    public static readonly RenditionLanguageCode Pus = new("PUS");

    public static readonly RenditionLanguageCode Que = new("QUE");

    public static readonly RenditionLanguageCode Qaa = new("QAA");

    public static readonly RenditionLanguageCode Ron = new("RON");

    public static readonly RenditionLanguageCode Roh = new("ROH");

    public static readonly RenditionLanguageCode Run = new("RUN");

    public static readonly RenditionLanguageCode Smo = new("SMO");

    public static readonly RenditionLanguageCode Sag = new("SAG");

    public static readonly RenditionLanguageCode San = new("SAN");

    public static readonly RenditionLanguageCode Srd = new("SRD");

    public static readonly RenditionLanguageCode Srb = new("SRB");

    public static readonly RenditionLanguageCode Sna = new("SNA");

    public static readonly RenditionLanguageCode Iii = new("III");

    public static readonly RenditionLanguageCode Snd = new("SND");

    public static readonly RenditionLanguageCode Sin = new("SIN");

    public static readonly RenditionLanguageCode Slk = new("SLK");

    public static readonly RenditionLanguageCode Slv = new("SLV");

    public static readonly RenditionLanguageCode Som = new("SOM");

    public static readonly RenditionLanguageCode Sot = new("SOT");

    public static readonly RenditionLanguageCode Sun = new("SUN");

    public static readonly RenditionLanguageCode Swa = new("SWA");

    public static readonly RenditionLanguageCode Ssw = new("SSW");

    public static readonly RenditionLanguageCode Swe = new("SWE");

    public static readonly RenditionLanguageCode Tgl = new("TGL");

    public static readonly RenditionLanguageCode Tah = new("TAH");

    public static readonly RenditionLanguageCode Tgk = new("TGK");

    public static readonly RenditionLanguageCode Tam = new("TAM");

    public static readonly RenditionLanguageCode Tat = new("TAT");

    public static readonly RenditionLanguageCode Tel = new("TEL");

    public static readonly RenditionLanguageCode Tha = new("THA");

    public static readonly RenditionLanguageCode Bod = new("BOD");

    public static readonly RenditionLanguageCode Tir = new("TIR");

    public static readonly RenditionLanguageCode Ton = new("TON");

    public static readonly RenditionLanguageCode Tso = new("TSO");

    public static readonly RenditionLanguageCode Tsn = new("TSN");

    public static readonly RenditionLanguageCode Tur = new("TUR");

    public static readonly RenditionLanguageCode Tuk = new("TUK");

    public static readonly RenditionLanguageCode Twi = new("TWI");

    public static readonly RenditionLanguageCode Uig = new("UIG");

    public static readonly RenditionLanguageCode Ukr = new("UKR");

    public static readonly RenditionLanguageCode Uzb = new("UZB");

    public static readonly RenditionLanguageCode Ven = new("VEN");

    public static readonly RenditionLanguageCode Vol = new("VOL");

    public static readonly RenditionLanguageCode Wln = new("WLN");

    public static readonly RenditionLanguageCode Cym = new("CYM");

    public static readonly RenditionLanguageCode Fry = new("FRY");

    public static readonly RenditionLanguageCode Wol = new("WOL");

    public static readonly RenditionLanguageCode Xho = new("XHO");

    public static readonly RenditionLanguageCode Yid = new("YID");

    public static readonly RenditionLanguageCode Yor = new("YOR");

    public static readonly RenditionLanguageCode Zha = new("ZHA");

    public static readonly RenditionLanguageCode Zul = new("ZUL");

    public static readonly RenditionLanguageCode Orj = new("ORJ");

    public static readonly RenditionLanguageCode Qpc = new("QPC");

    public static readonly RenditionLanguageCode Tng = new("TNG");

    public static readonly RenditionLanguageCode Srp = new("SRP");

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
