using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Timeline
{
	// Token: 0x0200000F RID: 15
	public class ICurvesOwner : Il2CppObjectBase
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000070EC File Offset: 0x000052EC
		public unsafe virtual string defaultCurvesName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICurvesOwner.NativeMethodInfoPtr_get_defaultCurvesName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00007144 File Offset: 0x00005344
		public unsafe virtual Object asset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICurvesOwner.NativeMethodInfoPtr_get_asset_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000071A8 File Offset: 0x000053A8
		public unsafe virtual Object assetOwner
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICurvesOwner.NativeMethodInfoPtr_get_assetOwner_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000720C File Offset: 0x0000540C
		public unsafe virtual TrackAsset targetTrack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICurvesOwner.NativeMethodInfoPtr_get_targetTrack_Public_Abstract_Virtual_New_get_TrackAsset_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007270 File Offset: 0x00005470
		// Note: this type is marked as 'beforefieldinit'.
		static ICurvesOwner()
		{
			Il2CppClassPointerStore<ICurvesOwner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "ICurvesOwner");
			ICurvesOwner.NativeMethodInfoPtr_get_defaultCurvesName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICurvesOwner>.NativeClassPtr, 100663440);
			ICurvesOwner.NativeMethodInfoPtr_get_asset_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICurvesOwner>.NativeClassPtr, 100663441);
			ICurvesOwner.NativeMethodInfoPtr_get_assetOwner_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICurvesOwner>.NativeClassPtr, 100663442);
			ICurvesOwner.NativeMethodInfoPtr_get_targetTrack_Public_Abstract_Virtual_New_get_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICurvesOwner>.NativeClassPtr, 100663443);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000072E6 File Offset: 0x000054E6
		public ICurvesOwner(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultCurvesName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_get_asset_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_get_assetOwner_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_get_targetTrack_Public_Abstract_Virtual_New_get_TrackAsset_0;
	}
}
