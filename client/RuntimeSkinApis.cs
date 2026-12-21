// Offline doubles only; production resolves matching native types lazily.
using System.Collections.Generic;
namespace COW {public partial class WeaponSkinData {public int inGameRes3P,inGameRes1P,previewRes;}}
namespace COW.GamePlay {
 public class MzDefaultItemDouble {public int KPEDHHLFHOA,DLMIEFLMLFP,BNBJAEJAAGA;public uint ItemID;}
 public class JLKLCBKGBAO {public uint Id,ENDGMIAMJMJ;public MzDefaultItemDouble PMPCPJMKEAD;public int Damage=20;public uint GetId(){return Id;}}
 public class OLNGGBOMAAE:GCommon.SingletonModule<OLNGGBOMAAE> {public Dictionary<uint,JLKLCBKGBAO> Weapons=new Dictionary<uint,JLKLCBKGBAO>();public JLKLCBKGBAO JHHFDGIMIEH(uint id){JLKLCBKGBAO d;return Weapons.TryGetValue(id,out d)?d:null;}}
}
