using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004CC RID: 1228
	public class TypeLoadExceptionHolder : Object
	{
		// Token: 0x06003BAC RID: 15276 RVA: 0x00148FC0 File Offset: 0x001471C0
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeLoadExceptionHolder(string typeName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeLoadExceptionHolder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeLoadExceptionHolder.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x00149024 File Offset: 0x00147224
		public unsafe string TypeName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeLoadExceptionHolder.NativeMethodInfoPtr_get_TypeName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x00149070 File Offset: 0x00147270
		// Note: this type is marked as 'beforefieldinit'.
		static TypeLoadExceptionHolder()
		{
			Il2CppClassPointerStore<TypeLoadExceptionHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "TypeLoadExceptionHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeLoadExceptionHolder>.NativeClassPtr);
			TypeLoadExceptionHolder.NativeFieldInfoPtr_m_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeLoadExceptionHolder>.NativeClassPtr, "m_typeName");
			TypeLoadExceptionHolder.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeLoadExceptionHolder>.NativeClassPtr, 100671533);
			TypeLoadExceptionHolder.NativeMethodInfoPtr_get_TypeName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeLoadExceptionHolder>.NativeClassPtr, 100671534);
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x0000215C File Offset: 0x0000035C
		public TypeLoadExceptionHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06003BB0 RID: 15280 RVA: 0x001490DC File Offset: 0x001472DC
		// (set) Token: 0x06003BB1 RID: 15281 RVA: 0x00149105 File Offset: 0x00147305
		public unsafe string m_typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeLoadExceptionHolder.NativeFieldInfoPtr_m_typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeLoadExceptionHolder.NativeFieldInfoPtr_m_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400328D RID: 12941
		private static readonly IntPtr NativeFieldInfoPtr_m_typeName;

		// Token: 0x0400328E RID: 12942
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x0400328F RID: 12943
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Internal_get_String_0;
	}
}
