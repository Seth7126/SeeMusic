using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x0200022C RID: 556
	public class TypeSpec : Object
	{
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x000A6028 File Offset: 0x000A4228
		public unsafe bool HasModifiers
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287072, RefRangeEnd = 1287073, XrefRangeStart = 1287072, XrefRangeEnd = 1287072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_get_HasModifiers_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000A6078 File Offset: 0x000A4278
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1287124, RefRangeEnd = 1287126, XrefRangeStart = 1287073, XrefRangeEnd = 1287124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetDisplayFullName(TypeSpec.DisplayNameFormat flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_GetDisplayFullName_Private_String_DisplayNameFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x000A60D8 File Offset: 0x000A42D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1287145, RefRangeEnd = 1287146, XrefRangeStart = 1287126, XrefRangeEnd = 1287145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringBuilder GetModifierString(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_GetModifierString_Private_StringBuilder_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x000A6148 File Offset: 0x000A4348
		public unsafe string DisplayFullName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1287148, RefRangeEnd = 1287150, XrefRangeStart = 1287146, XrefRangeEnd = 1287148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_get_DisplayFullName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x000A6194 File Offset: 0x000A4394
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1287151, RefRangeEnd = 1287152, XrefRangeStart = 1287150, XrefRangeEnd = 1287151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeSpec Parse(string typeName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_Parse_Internal_Static_TypeSpec_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeSpec>(intPtr3) : null;
			}
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000A61F4 File Offset: 0x000A43F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287152, XrefRangeEnd = 1287161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnescapeInternalName(string displayName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_UnescapeInternalName_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000A6248 File Offset: 0x000A4448
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1287182, RefRangeEnd = 1287183, XrefRangeStart = 1287161, XrefRangeEnd = 1287182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type Resolve(Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase, ref StackCrawlMark stackMark)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyResolver);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeResolver);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnError;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_Resolve_Internal_Type_Func_2_AssemblyName_Assembly_Func_4_Assembly_String_Boolean_Type_Boolean_Boolean_byref_StackCrawlMark_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x000A6308 File Offset: 0x000A4508
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1287197, RefRangeEnd = 1287199, XrefRangeStart = 1287183, XrefRangeEnd = 1287197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddName(string type_name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(type_name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_AddName_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x000A6364 File Offset: 0x000A4564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287199, XrefRangeEnd = 1287210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddModifier(ModifierSpec md)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(md);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_AddModifier_Private_Void_ModifierSpec_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x000A63C0 File Offset: 0x000A45C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287210, XrefRangeEnd = 1287216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SkipSpace(string name, ref int pos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_SkipSpace_Private_Static_Void_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000A6420 File Offset: 0x000A4620
		[CallerCount(0)]
		public unsafe static void BoundCheck(int idx, string s)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_BoundCheck_Private_Static_Void_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x000A6480 File Offset: 0x000A4680
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1287040, RefRangeEnd = 1287043, XrefRangeStart = 1287040, XrefRangeEnd = 1287043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeIdentifier ParsedTypeIdentifier(string displayName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_ParsedTypeIdentifier_Private_Static_TypeIdentifier_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeIdentifier>(intPtr3) : null;
			}
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x000A64E0 File Offset: 0x000A46E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1287240, RefRangeEnd = 1287241, XrefRangeStart = 1287216, XrefRangeEnd = 1287240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeSpec Parse(string name, ref int p, bool is_recurse, bool allow_aqn)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &p;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref is_recurse;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allow_aqn;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr_Parse_Private_Static_TypeSpec_String_byref_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeSpec>(intPtr3) : null;
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x000A6578 File Offset: 0x000A4778
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeSpec()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeSpec.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x000A65C4 File Offset: 0x000A47C4
		// Note: this type is marked as 'beforefieldinit'.
		static TypeSpec()
		{
			Il2CppClassPointerStore<TypeSpec>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TypeSpec");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr);
			TypeSpec.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, "name");
			TypeSpec.NativeFieldInfoPtr_assembly_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, "assembly_name");
			TypeSpec.NativeFieldInfoPtr_nested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, "nested");
			TypeSpec.NativeFieldInfoPtr_generic_params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, "generic_params");
			TypeSpec.NativeFieldInfoPtr_modifier_spec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, "modifier_spec");
			TypeSpec.NativeFieldInfoPtr_is_byref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, "is_byref");
			TypeSpec.NativeFieldInfoPtr_display_fullname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, "display_fullname");
			TypeSpec.NativeMethodInfoPtr_get_HasModifiers_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667560);
			TypeSpec.NativeMethodInfoPtr_GetDisplayFullName_Private_String_DisplayNameFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667561);
			TypeSpec.NativeMethodInfoPtr_GetModifierString_Private_StringBuilder_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667562);
			TypeSpec.NativeMethodInfoPtr_get_DisplayFullName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667563);
			TypeSpec.NativeMethodInfoPtr_Parse_Internal_Static_TypeSpec_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667564);
			TypeSpec.NativeMethodInfoPtr_UnescapeInternalName_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667565);
			TypeSpec.NativeMethodInfoPtr_Resolve_Internal_Type_Func_2_AssemblyName_Assembly_Func_4_Assembly_String_Boolean_Type_Boolean_Boolean_byref_StackCrawlMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667566);
			TypeSpec.NativeMethodInfoPtr_AddName_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667567);
			TypeSpec.NativeMethodInfoPtr_AddModifier_Private_Void_ModifierSpec_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667568);
			TypeSpec.NativeMethodInfoPtr_SkipSpace_Private_Static_Void_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667569);
			TypeSpec.NativeMethodInfoPtr_BoundCheck_Private_Static_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667570);
			TypeSpec.NativeMethodInfoPtr_ParsedTypeIdentifier_Private_Static_TypeIdentifier_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667571);
			TypeSpec.NativeMethodInfoPtr_Parse_Private_Static_TypeSpec_String_byref_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667572);
			TypeSpec.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeSpec>.NativeClassPtr, 100667573);
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x0000215C File Offset: 0x0000035C
		public TypeSpec(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001BB3 RID: 7091 RVA: 0x000A6798 File Offset: 0x000A4998
		// (set) Token: 0x06001BB4 RID: 7092 RVA: 0x000A67CC File Offset: 0x000A49CC
		public unsafe TypeIdentifier name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeIdentifier>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x000A67F4 File Offset: 0x000A49F4
		// (set) Token: 0x06001BB6 RID: 7094 RVA: 0x000A681D File Offset: 0x000A4A1D
		public unsafe string assembly_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_assembly_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_assembly_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x000A6844 File Offset: 0x000A4A44
		// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x000A6878 File Offset: 0x000A4A78
		public unsafe List<TypeIdentifier> nested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_nested);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TypeIdentifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_nested), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x000A68A0 File Offset: 0x000A4AA0
		// (set) Token: 0x06001BBA RID: 7098 RVA: 0x000A68D4 File Offset: 0x000A4AD4
		public unsafe List<TypeSpec> generic_params
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_generic_params);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TypeSpec>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_generic_params), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x000A68FC File Offset: 0x000A4AFC
		// (set) Token: 0x06001BBC RID: 7100 RVA: 0x000A6930 File Offset: 0x000A4B30
		public unsafe List<ModifierSpec> modifier_spec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_modifier_spec);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ModifierSpec>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_modifier_spec), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x000A6958 File Offset: 0x000A4B58
		// (set) Token: 0x06001BBE RID: 7102 RVA: 0x000A6980 File Offset: 0x000A4B80
		public unsafe bool is_byref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_is_byref);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_is_byref)) = value;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x000A69A4 File Offset: 0x000A4BA4
		// (set) Token: 0x06001BC0 RID: 7104 RVA: 0x000A69CD File Offset: 0x000A4BCD
		public unsafe string display_fullname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_display_fullname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeSpec.NativeFieldInfoPtr_display_fullname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001AE2 RID: 6882
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04001AE3 RID: 6883
		private static readonly IntPtr NativeFieldInfoPtr_assembly_name;

		// Token: 0x04001AE4 RID: 6884
		private static readonly IntPtr NativeFieldInfoPtr_nested;

		// Token: 0x04001AE5 RID: 6885
		private static readonly IntPtr NativeFieldInfoPtr_generic_params;

		// Token: 0x04001AE6 RID: 6886
		private static readonly IntPtr NativeFieldInfoPtr_modifier_spec;

		// Token: 0x04001AE7 RID: 6887
		private static readonly IntPtr NativeFieldInfoPtr_is_byref;

		// Token: 0x04001AE8 RID: 6888
		private static readonly IntPtr NativeFieldInfoPtr_display_fullname;

		// Token: 0x04001AE9 RID: 6889
		private static readonly IntPtr NativeMethodInfoPtr_get_HasModifiers_Internal_get_Boolean_0;

		// Token: 0x04001AEA RID: 6890
		private static readonly IntPtr NativeMethodInfoPtr_GetDisplayFullName_Private_String_DisplayNameFormat_0;

		// Token: 0x04001AEB RID: 6891
		private static readonly IntPtr NativeMethodInfoPtr_GetModifierString_Private_StringBuilder_StringBuilder_0;

		// Token: 0x04001AEC RID: 6892
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayFullName_Internal_get_String_0;

		// Token: 0x04001AED RID: 6893
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_Static_TypeSpec_String_0;

		// Token: 0x04001AEE RID: 6894
		private static readonly IntPtr NativeMethodInfoPtr_UnescapeInternalName_Internal_Static_String_String_0;

		// Token: 0x04001AEF RID: 6895
		private static readonly IntPtr NativeMethodInfoPtr_Resolve_Internal_Type_Func_2_AssemblyName_Assembly_Func_4_Assembly_String_Boolean_Type_Boolean_Boolean_byref_StackCrawlMark_0;

		// Token: 0x04001AF0 RID: 6896
		private static readonly IntPtr NativeMethodInfoPtr_AddName_Private_Void_String_0;

		// Token: 0x04001AF1 RID: 6897
		private static readonly IntPtr NativeMethodInfoPtr_AddModifier_Private_Void_ModifierSpec_0;

		// Token: 0x04001AF2 RID: 6898
		private static readonly IntPtr NativeMethodInfoPtr_SkipSpace_Private_Static_Void_String_byref_Int32_0;

		// Token: 0x04001AF3 RID: 6899
		private static readonly IntPtr NativeMethodInfoPtr_BoundCheck_Private_Static_Void_Int32_String_0;

		// Token: 0x04001AF4 RID: 6900
		private static readonly IntPtr NativeMethodInfoPtr_ParsedTypeIdentifier_Private_Static_TypeIdentifier_String_0;

		// Token: 0x04001AF5 RID: 6901
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Private_Static_TypeSpec_String_byref_Int32_Boolean_Boolean_0;

		// Token: 0x04001AF6 RID: 6902
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200022D RID: 557
		[Flags]
		public enum DisplayNameFormat
		{
			// Token: 0x04001AF8 RID: 6904
			Default = 0,
			// Token: 0x04001AF9 RID: 6905
			WANT_ASSEMBLY = 1,
			// Token: 0x04001AFA RID: 6906
			NO_MODIFIERS = 2
		}
	}
}
