using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000396 RID: 918
	public sealed class Skybox : Behaviour
	{
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x00030EB0 File Offset: 0x0002F0B0
		// (set) Token: 0x060011E3 RID: 4579 RVA: 0x00030F5B File Offset: 0x0002F15B
		public unsafe Material material
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767914, XrefRangeEnd = 767916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Skybox.NativeMethodInfoPtr_get_material_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			set
			{
				Skybox.set_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00030F08 File Offset: 0x0002F108
		// Note: this type is marked as 'beforefieldinit'.
		static Skybox()
		{
			Il2CppClassPointerStore<Skybox>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Skybox");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Skybox>.NativeClassPtr);
			Skybox.NativeMethodInfoPtr_get_material_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Skybox>.NativeClassPtr, 100664323);
			Skybox.set_materialDelegateField = IL2CPP.ResolveICall<Skybox.set_materialDelegate>("UnityEngine.Skybox::set_material");
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x000133D1 File Offset: 0x000115D1
		public Skybox(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeMethodInfoPtr_get_material_Public_get_Material_0;

		// Token: 0x0400092A RID: 2346
		private static readonly Skybox.set_materialDelegate set_materialDelegateField;

		// Token: 0x02000397 RID: 919
		// (Invoke) Token: 0x060011E5 RID: 4581
		private delegate void set_materialDelegate(IntPtr @this, IntPtr value);
	}
}
