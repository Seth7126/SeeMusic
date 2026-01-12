using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200001B RID: 27
	public static class GlobalMesh : global::Il2CppSystem.Object
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x000083EC File Offset: 0x000065EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1030729, RefRangeEnd = 1030730, XrefRangeStart = 1030691, XrefRangeEnd = 1030729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Mesh Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlobalMesh.NativeMethodInfoPtr_Get_Public_Static_Mesh_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00008434 File Offset: 0x00006634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030730, XrefRangeEnd = 1030743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Destroy()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlobalMesh.NativeMethodInfoPtr_Destroy_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00008468 File Offset: 0x00006668
		// Note: this type is marked as 'beforefieldinit'.
		static GlobalMesh()
		{
			Il2CppClassPointerStore<GlobalMesh>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "GlobalMesh");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlobalMesh>.NativeClassPtr);
			GlobalMesh.NativeFieldInfoPtr_ms_Mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalMesh>.NativeClassPtr, "ms_Mesh");
			GlobalMesh.NativeFieldInfoPtr_ms_DoubleSided = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalMesh>.NativeClassPtr, "ms_DoubleSided");
			GlobalMesh.NativeMethodInfoPtr_Get_Public_Static_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlobalMesh>.NativeClassPtr, 100663428);
			GlobalMesh.NativeMethodInfoPtr_Destroy_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlobalMesh>.NativeClassPtr, 100663429);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000027A0 File Offset: 0x000009A0
		public GlobalMesh(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000084E8 File Offset: 0x000066E8
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00008513 File Offset: 0x00006713
		public unsafe static Mesh ms_Mesh
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GlobalMesh.NativeFieldInfoPtr_ms_Mesh, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GlobalMesh.NativeFieldInfoPtr_ms_Mesh, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00008528 File Offset: 0x00006728
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00008546 File Offset: 0x00006746
		public unsafe static bool ms_DoubleSided
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(GlobalMesh.NativeFieldInfoPtr_ms_DoubleSided, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GlobalMesh.NativeFieldInfoPtr_ms_DoubleSided, (void*)(&value));
			}
		}

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_ms_Mesh;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr_ms_DoubleSided;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_Mesh_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_Destroy_Public_Static_Void_0;
	}
}
