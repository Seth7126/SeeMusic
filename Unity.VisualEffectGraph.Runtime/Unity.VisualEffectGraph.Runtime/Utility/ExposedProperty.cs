using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class ExposedProperty : Object
	{
		// Token: 0x06000212 RID: 530 RVA: 0x00009EE8 File Offset: 0x000080E8
		[CallerCount(94)]
		[CachedScanResults(RefRangeStart = 1138317, RefRangeEnd = 1138411, XrefRangeStart = 1138312, XrefRangeEnd = 1138317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator ExposedProperty(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExposedProperty.NativeMethodInfoPtr_op_Implicit_Public_Static_ExposedProperty_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr3) : null;
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00009F48 File Offset: 0x00008148
		[CallerCount(0)]
		public unsafe static explicit operator string(ExposedProperty parameter)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExposedProperty.NativeMethodInfoPtr_op_Explicit_Public_Static_String_ExposedProperty_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00009F9C File Offset: 0x0000819C
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 1138413, RefRangeEnd = 1138448, XrefRangeStart = 1138411, XrefRangeEnd = 1138413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator int(ExposedProperty parameter)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExposedProperty.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_ExposedProperty_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00009FF4 File Offset: 0x000081F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138448, XrefRangeEnd = 1138454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExposedProperty operator +(ExposedProperty self, ExposedProperty other)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExposedProperty.NativeMethodInfoPtr_op_Addition_Public_Static_ExposedProperty_ExposedProperty_ExposedProperty_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr3) : null;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000A06C File Offset: 0x0000826C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138454, XrefRangeEnd = 1138455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExposedProperty()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExposedProperty.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000A0B8 File Offset: 0x000082B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 570488, RefRangeEnd = 570490, XrefRangeStart = 570488, XrefRangeEnd = 570490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExposedProperty(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExposedProperty.NativeMethodInfoPtr__ctor_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000A11C File Offset: 0x0000831C
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExposedProperty.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000A174 File Offset: 0x00008374
		// Note: this type is marked as 'beforefieldinit'.
		static ExposedProperty()
		{
			Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "ExposedProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr);
			ExposedProperty.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, "m_Name");
			ExposedProperty.NativeFieldInfoPtr_m_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, "m_Id");
			ExposedProperty.NativeMethodInfoPtr_op_Implicit_Public_Static_ExposedProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, 100663434);
			ExposedProperty.NativeMethodInfoPtr_op_Explicit_Public_Static_String_ExposedProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, 100663435);
			ExposedProperty.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_ExposedProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, 100663436);
			ExposedProperty.NativeMethodInfoPtr_op_Addition_Public_Static_ExposedProperty_ExposedProperty_ExposedProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, 100663437);
			ExposedProperty.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, 100663438);
			ExposedProperty.NativeMethodInfoPtr__ctor_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, 100663439);
			ExposedProperty.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExposedProperty>.NativeClassPtr, 100663440);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000300B File Offset: 0x0000120B
		public ExposedProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000A258 File Offset: 0x00008458
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000A281 File Offset: 0x00008481
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExposedProperty.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExposedProperty.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000A2A8 File Offset: 0x000084A8
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000A2D0 File Offset: 0x000084D0
		public unsafe int m_Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExposedProperty.NativeFieldInfoPtr_m_Id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExposedProperty.NativeFieldInfoPtr_m_Id)) = value;
			}
		}

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_m_Id;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ExposedProperty_String_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_String_ExposedProperty_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_ExposedProperty_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_ExposedProperty_ExposedProperty_ExposedProperty_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
