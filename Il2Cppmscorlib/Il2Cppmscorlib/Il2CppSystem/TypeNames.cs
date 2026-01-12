using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000225 RID: 549
	public class TypeNames : Object
	{
		// Token: 0x06001B77 RID: 7031 RVA: 0x000A53BD File Offset: 0x000A35BD
		// Note: this type is marked as 'beforefieldinit'.
		static TypeNames()
		{
			Il2CppClassPointerStore<TypeNames>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TypeNames");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeNames>.NativeClassPtr);
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x0000215C File Offset: 0x0000035C
		public TypeNames(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x02000226 RID: 550
		public class ATypeName : Object
		{
			// Token: 0x17000505 RID: 1285
			// (get) Token: 0x06001B79 RID: 7033 RVA: 0x000A53E4 File Offset: 0x000A35E4
			public unsafe virtual string DisplayName
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeNames.ATypeName.NativeMethodInfoPtr_get_DisplayName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06001B7A RID: 7034 RVA: 0x000A543C File Offset: 0x000A363C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287007, XrefRangeEnd = 1287008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Equals(TypeName other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeNames.ATypeName.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TypeName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B7B RID: 7035 RVA: 0x000A54A4 File Offset: 0x000A36A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287008, XrefRangeEnd = 1287009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeNames.ATypeName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001B7C RID: 7036 RVA: 0x000A5500 File Offset: 0x000A3700
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287009, XrefRangeEnd = 1287013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeNames.ATypeName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001B7D RID: 7037 RVA: 0x000A5574 File Offset: 0x000A3774
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ATypeName()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeNames.ATypeName.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B7E RID: 7038 RVA: 0x000A55C0 File Offset: 0x000A37C0
			// Note: this type is marked as 'beforefieldinit'.
			static ATypeName()
			{
				Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeNames>.NativeClassPtr, "ATypeName");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr);
				TypeNames.ATypeName.NativeMethodInfoPtr_get_DisplayName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr, 100667540);
				TypeNames.ATypeName.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TypeName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr, 100667541);
				TypeNames.ATypeName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr, 100667542);
				TypeNames.ATypeName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr, 100667543);
				TypeNames.ATypeName.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeNames.ATypeName>.NativeClassPtr, 100667544);
			}

			// Token: 0x06001B7F RID: 7039 RVA: 0x0000215C File Offset: 0x0000035C
			public ATypeName(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001AC9 RID: 6857
			private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Abstract_Virtual_New_get_String_0;

			// Token: 0x04001ACA RID: 6858
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TypeName_0;

			// Token: 0x04001ACB RID: 6859
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x04001ACC RID: 6860
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04001ACD RID: 6861
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}
	}
}
