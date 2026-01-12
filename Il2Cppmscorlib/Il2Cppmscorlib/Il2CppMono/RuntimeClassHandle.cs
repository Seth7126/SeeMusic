using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000033 RID: 51
	[StructLayout(2)]
	public struct RuntimeClassHandle
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x000069D0 File Offset: 0x00004BD0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeClassHandle(RuntimeStructs.MonoClass* value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeClassHandle.NativeMethodInfoPtr__ctor_Internal_Void_ptr_MonoClass_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00006A1C File Offset: 0x00004C1C
		public unsafe RuntimeStructs.MonoClass* Value
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeClassHandle.NativeMethodInfoPtr_get_Value_Internal_get_ptr_MonoClass_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeStructs.MonoClass*>(intPtr3) : null;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00006A64 File Offset: 0x00004C64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187022, XrefRangeEnd = 1187033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeClassHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006ABC File Offset: 0x00004CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187033, XrefRangeEnd = 1187035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeClassHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00006B00 File Offset: 0x00004D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187035, XrefRangeEnd = 1187036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetTypeFromClass(RuntimeStructs.MonoClass* klass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(klass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeClassHandle.NativeMethodInfoPtr_GetTypeFromClass_Internal_Static_IntPtr_ptr_MonoClass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006B58 File Offset: 0x00004D58
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1187038, RefRangeEnd = 1187043, XrefRangeStart = 1187036, XrefRangeEnd = 1187038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeTypeHandle GetTypeHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeClassHandle.NativeMethodInfoPtr_GetTypeHandle_Internal_RuntimeTypeHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00006B9C File Offset: 0x00004D9C
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeClassHandle()
		{
			Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "RuntimeClassHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr);
			RuntimeClassHandle.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, "value");
			RuntimeClassHandle.NativeMethodInfoPtr__ctor_Internal_Void_ptr_MonoClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, 100663396);
			RuntimeClassHandle.NativeMethodInfoPtr_get_Value_Internal_get_ptr_MonoClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, 100663398);
			RuntimeClassHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, 100663399);
			RuntimeClassHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, 100663400);
			RuntimeClassHandle.NativeMethodInfoPtr_GetTypeFromClass_Internal_Static_IntPtr_ptr_MonoClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, 100663401);
			RuntimeClassHandle.NativeMethodInfoPtr_GetTypeHandle_Internal_RuntimeTypeHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, 100663402);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00006C58 File Offset: 0x00004E58
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeClassHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ptr_MonoClass_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Internal_get_ptr_MonoClass_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeFromClass_Internal_Static_IntPtr_ptr_MonoClass_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeHandle_Internal_RuntimeTypeHandle_0;

		// Token: 0x040001CD RID: 461
		[FieldOffset(0)]
		public IntPtr value;
	}
}
