using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x0200006C RID: 108
	[StructLayout(2)]
	public struct MeshId
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x00006428 File Offset: 0x00004628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172258, XrefRangeEnd = 1172268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshId.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00006464 File Offset: 0x00004664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000064A8 File Offset: 0x000046A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172268, XrefRangeEnd = 1172273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00006500 File Offset: 0x00004700
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 772684, RefRangeEnd = 772686, XrefRangeStart = 772684, XrefRangeEnd = 772686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(MeshId other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshId.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MeshId_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00006554 File Offset: 0x00004754
		// Note: this type is marked as 'beforefieldinit'.
		static MeshId()
		{
			Il2CppClassPointerStore<MeshId>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "MeshId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshId>.NativeClassPtr);
			MeshId.NativeFieldInfoPtr_s_InvalidId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshId>.NativeClassPtr, "s_InvalidId");
			MeshId.NativeFieldInfoPtr_m_SubId1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshId>.NativeClassPtr, "m_SubId1");
			MeshId.NativeFieldInfoPtr_m_SubId2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshId>.NativeClassPtr, "m_SubId2");
			MeshId.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshId>.NativeClassPtr, 100663370);
			MeshId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshId>.NativeClassPtr, 100663371);
			MeshId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshId>.NativeClassPtr, 100663372);
			MeshId.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MeshId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshId>.NativeClassPtr, 100663373);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00006610 File Offset: 0x00004810
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MeshId>.NativeClassPtr, ref this));
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00006624 File Offset: 0x00004824
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00006642 File Offset: 0x00004842
		public unsafe static MeshId s_InvalidId
		{
			get
			{
				MeshId meshId;
				IL2CPP.il2cpp_field_static_get_value(MeshId.NativeFieldInfoPtr_s_InvalidId, (void*)(&meshId));
				return meshId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshId.NativeFieldInfoPtr_s_InvalidId, (void*)(&value));
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00006654 File Offset: 0x00004854
		public static bool operator ==(MeshId id1, MeshId id2)
		{
			return id1.m_SubId1 == id2.m_SubId1 && id1.m_SubId2 == id2.m_SubId2;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00006688 File Offset: 0x00004888
		public static bool operator !=(MeshId id1, MeshId id2)
		{
			return id1.m_SubId1 != id2.m_SubId1 || id1.m_SubId2 != id2.m_SubId2;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001FA RID: 506 RVA: 0x000066BC File Offset: 0x000048BC
		public static MeshId InvalidId
		{
			get
			{
				return MeshId.s_InvalidId;
			}
		}

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeFieldInfoPtr_s_InvalidId;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeFieldInfoPtr_m_SubId1;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeFieldInfoPtr_m_SubId2;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MeshId_0;

		// Token: 0x0400012A RID: 298
		[FieldOffset(0)]
		public ulong m_SubId1;

		// Token: 0x0400012B RID: 299
		[FieldOffset(8)]
		public ulong m_SubId2;
	}
}
