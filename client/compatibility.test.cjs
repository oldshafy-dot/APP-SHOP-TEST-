// Prevent new eager game/Unity dependencies from silently returning in this hotfix.
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const {inspect}=require('../inspect_patch.cjs');
const baseline=JSON.parse(fs.readFileSync(path.join(__dirname,'compatibility-baseline-r1423.json')));
const patch=inspect(fs.readFileSync(path.join(__dirname,'dist/Assembly-CSharp-patch.bytes')));
const native=s=>/^(UnityEngine\.|COW\.|FMMPPDGAMIJ,)/.test(s);
const signature=m=>m.owner+'.'+m.name+'('+m.parameters.join(',')+')';
const addedTypes=patch.types.filter(t=>native(t)&&!baseline.types.includes(t)&&!/^COW\.(WeaponSkinData|GamePlay\.LLKBKJNHFAO|PendingNotification|UIHudKillNotificationController|COWGameEntry), Assembly-CSharp,/.test(t));
const allowedAddedCalls=new Set(['COW.GamePlay.Player, Assembly-CSharp, Version=0.86.0.518, Culture=neutral, PublicKeyToken=null.get_IsPrepareAttack()','COW.GamePlay.Player, Assembly-CSharp, Version=0.86.0.518, Culture=neutral, PublicKeyToken=null.GetHipTF()','UnityEngine.Vector3, UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null.op_Multiply(UnityEngine.Vector3, UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null,System.Single, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089)']);
const addedCalls=patch.externMethods.filter(m=>native(m.owner)&&!baseline.externs.includes(signature(m))&&!allowedAddedCalls.has(signature(m))).map(signature);
assert.deepEqual(addedTypes,[],'New eager game/Unity types compared with the working R14.23 build');
assert.deepEqual(addedCalls,[],'New eager game/Unity calls compared with the working R14.23 build');
console.log('PASS: only the verified native effect-getter owner and return type were added; no new native extern calls.');

// R14.50 intentionally hooks this native getter; both types are required by its existing AOT wrapper.
assert.equal(patch.fixes.length,5);
assert.equal(patch.fixes.filter(f=>f.method.name==='AODNHLEDDMK'&&f.method.owner.startsWith('COW.GamePlay.LLKBKJNHFAO,')&&f.method.parameters.length===0).length,1);

assert.equal(patch.fixes.filter(f=>f.method.name==='AddPendingNotificationToQueue'&&f.method.owner.startsWith('COW.UIHudKillNotificationController,')).length,1);
