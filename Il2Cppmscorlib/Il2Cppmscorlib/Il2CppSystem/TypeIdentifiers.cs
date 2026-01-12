using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000227 RID: 551
	public class TypeIdentifiers : Object
	{
		// Token: 0x06001B80 RID: 7040 RVA: 0x000A5650 File Offset: 0x000A3850
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1287040, RefRangeEnd = 1287043, XrefRangeStart = 1287034, XrefRangeEnd = 1287040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeIdentifier FromDisplay(string displayName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeIdentifiers.NativeMethodInfoPtr_FromDisplay_Internal_Static_TypeIdentifier_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeIdentifier>(intPtr3) : null;
			}
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x000A56AE File Offset: 0x000A38AE
		// Note: this type is marked as 'beforefieldinit'.
		static TypeIdentifiers()
		{
			Il2CppClassPointerStore<TypeIdentifiers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TypeIdentifiers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeIdentifiers>.NativeClassPtr);
			TypeIdentifiers.NativeMethodInfoPtr_FromDisplay_Internal_Static_TypeIdentifier_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeIdentifiers>.NativeClassPtr, 100667545);
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x0000215C File Offset: 0x0000035C
		public TypeIdentifiers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001ACE RID: 6862
		private static readonly IntPtr NativeMethodInfoPtr_FromDisplay_Internal_Static_TypeIdentifier_String_0;

		// Token: 0x02000228 RID: 552
		public class Display : TypeNames.ATypeName
		{
			// Token: 0x06001B83 RID: 7043 RVA: 0x000A56E8 File Offset: 0x000A38E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287013, XrefRangeEnd = 1287016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Display(string displayName)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeIdentifiers.Display.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000508 RID: 1288
			// (get) Token: 0x06001B84 RID: 7044 RVA: 0x000A574C File Offset: 0x000A394C
			public unsafe override string DisplayName
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeIdentifiers.Display.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000509 RID: 1289
			// (get) Token: 0x06001B85 RID: 7045 RVA: 0x000A57A4 File Offset: 0x000A39A4
			public unsafe virtual string InternalName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287016, XrefRangeEnd = 1287025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeIdentifiers.Display.NativeMethodInfoPtr_get_InternalName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06001B86 RID: 7046 RVA: 0x000A57F0 File Offset: 0x000A39F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287025, XrefRangeEnd = 1287034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string GetInternalName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeIdentifiers.Display.NativeMethodInfoPtr_GetInternalName_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06001B87 RID: 7047 RVA: 0x000A583C File Offset: 0x000A3A3C
			// Note: this type is marked as 'beforefieldinit'.
			static Display()
			{
				Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeIdentifiers>.NativeClassPtr, "Display");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr);
				TypeIdentifiers.Display.NativeFieldInfoPtr_displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr, "displayName");
				TypeIdentifiers.Display.NativeFieldInfoPtr_internal_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr, "internal_name");
				TypeIdentifiers.Display.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr, 100667546);
				TypeIdentifiers.Display.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr, 100667547);
				TypeIdentifiers.Display.NativeMethodInfoPtr_get_InternalName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr, 100667548);
				TypeIdentifiers.Display.NativeMethodInfoPtr_GetInternalName_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeIdentifiers.Display>.NativeClassPtr, 100667549);
			}

			// Token: 0x06001B88 RID: 7048 RVA: 0x000A58DF File Offset: 0x000A3ADF
			public Display(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000506 RID: 1286
			// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000A58E8 File Offset: 0x000A3AE8
			// (set) Token: 0x06001B8A RID: 7050 RVA: 0x000A5911 File Offset: 0x000A3B11
			public unsafe string displayName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeIdentifiers.Display.NativeFieldInfoPtr_displayName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeIdentifiers.Display.NativeFieldInfoPtr_displayName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000507 RID: 1287
			// (get) Token: 0x06001B8B RID: 7051 RVA: 0x000A5938 File Offset: 0x000A3B38
			// (set) Token: 0x06001B8C RID: 7052 RVA: 0x000A5961 File Offset: 0x000A3B61
			public unsafe string internal_name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeIdentifiers.Display.NativeFieldInfoPtr_internal_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeIdentifiers.Display.NativeFieldInfoPtr_internal_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001ACF RID: 6863
			private static readonly IntPtr NativeFieldInfoPtr_displayName;

			// Token: 0x04001AD0 RID: 6864
			private static readonly IntPtr NativeFieldInfoPtr_internal_name;

			// Token: 0x04001AD1 RID: 6865
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

			// Token: 0x04001AD2 RID: 6866
			private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_get_String_0;

			// Token: 0x04001AD3 RID: 6867
			private static readonly IntPtr NativeMethodInfoPtr_get_InternalName_Public_Virtual_Final_New_get_String_0;

			// Token: 0x04001AD4 RID: 6868
			private static readonly IntPtr NativeMethodInfoPtr_GetInternalName_Private_String_0;
		}
	}
}
