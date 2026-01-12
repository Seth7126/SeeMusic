using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000079 RID: 121
	public class FSharpUtils : Object
	{
		// Token: 0x0600061F RID: 1567 RVA: 0x00022804 File Offset: 0x00020A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885312, RefRangeEnd = 885313, XrefRangeStart = 885228, XrefRangeEnd = 885312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FSharpUtils(Assembly fsharpCoreAssembly)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fsharpCoreAssembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr__ctor_Private_Void_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x00022868 File Offset: 0x00020A68
		public unsafe static FSharpUtils Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885313, XrefRangeEnd = 885317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_Instance_Public_Static_get_FSharpUtils_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FSharpUtils>(intPtr3) : null;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x000228B0 File Offset: 0x00020AB0
		public unsafe Assembly FSharpCoreAssembly
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_FSharpCoreAssembly_Private_set_Void_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0002290C File Offset: 0x00020B0C
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x00022964 File Offset: 0x00020B64
		public unsafe MethodCall<Object, Object> IsUnion
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_IsUnion_Public_get_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_IsUnion_Private_set_Void_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x000229C0 File Offset: 0x00020BC0
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x00022A18 File Offset: 0x00020C18
		public unsafe MethodCall<Object, Object> GetUnionCases
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_GetUnionCases_Public_get_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_GetUnionCases_Private_set_Void_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00022A74 File Offset: 0x00020C74
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x00022ACC File Offset: 0x00020CCC
		public unsafe MethodCall<Object, Object> PreComputeUnionTagReader
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_PreComputeUnionTagReader_Public_get_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_PreComputeUnionTagReader_Private_set_Void_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x00022B28 File Offset: 0x00020D28
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x00022B80 File Offset: 0x00020D80
		public unsafe MethodCall<Object, Object> PreComputeUnionReader
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_PreComputeUnionReader_Public_get_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_PreComputeUnionReader_Private_set_Void_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00022BDC File Offset: 0x00020DDC
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x00022C34 File Offset: 0x00020E34
		public unsafe MethodCall<Object, Object> PreComputeUnionConstructor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_PreComputeUnionConstructor_Public_get_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_PreComputeUnionConstructor_Private_set_Void_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00022C90 File Offset: 0x00020E90
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x00022CE8 File Offset: 0x00020EE8
		public unsafe Func<Object, Object> GetUnionCaseInfoDeclaringType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoDeclaringType_Public_get_Func_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoDeclaringType_Private_set_Void_Func_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00022D44 File Offset: 0x00020F44
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x00022D9C File Offset: 0x00020F9C
		public unsafe Func<Object, Object> GetUnionCaseInfoName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoName_Public_get_Func_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoName_Private_set_Void_Func_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00022DF8 File Offset: 0x00020FF8
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00022E50 File Offset: 0x00021050
		public unsafe Func<Object, Object> GetUnionCaseInfoTag
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoTag_Public_get_Func_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoTag_Private_set_Void_Func_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x00022EAC File Offset: 0x000210AC
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x00022F04 File Offset: 0x00021104
		public unsafe MethodCall<Object, Object> GetUnionCaseInfoFields
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoFields_Public_get_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoFields_Private_set_Void_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00022F60 File Offset: 0x00021160
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 885337, RefRangeEnd = 885340, XrefRangeStart = 885317, XrefRangeEnd = 885337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnsureInitialized(Assembly fsharpCoreAssembly)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fsharpCoreAssembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_EnsureInitialized_Public_Static_Void_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00022FAC File Offset: 0x000211AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885340, XrefRangeEnd = 885343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetMethodWithNonPublicFallback(Type type, string methodName, BindingFlags bindingFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bindingFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_GetMethodWithNonPublicFallback_Private_Static_MethodInfo_Type_String_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00023038 File Offset: 0x00021238
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 885374, RefRangeEnd = 885377, XrefRangeStart = 885343, XrefRangeEnd = 885374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCall<Object, Object> CreateFSharpFuncCall(Type type, string methodName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_CreateFSharpFuncCall_Private_Static_MethodCall_2_Object_Object_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr3) : null;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000230B0 File Offset: 0x000212B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885390, RefRangeEnd = 885391, XrefRangeStart = 885377, XrefRangeEnd = 885390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectConstructor<Object> CreateSeq(Type t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_CreateSeq_Public_ObjectConstructor_1_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00023120 File Offset: 0x00021320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885410, RefRangeEnd = 885411, XrefRangeStart = 885391, XrefRangeEnd = 885410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectConstructor<Object> CreateMap(Type keyType, Type valueType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(keyType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.NativeMethodInfoPtr_CreateMap_Public_ObjectConstructor_1_Object_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000231A8 File Offset: 0x000213A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885411, XrefRangeEnd = 885440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectConstructor<Object> BuildMapCreator<TKey, TValue>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.MethodInfoStoreGeneric_BuildMapCreator_Public_ObjectConstructor_1_Object_0<TKey, TValue>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00023200 File Offset: 0x00021400
		// Note: this type is marked as 'beforefieldinit'.
		static FSharpUtils()
		{
			Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "FSharpUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr);
			FSharpUtils.NativeFieldInfoPtr_Lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "Lock");
			FSharpUtils.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "_instance");
			FSharpUtils.NativeFieldInfoPtr__ofSeq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "_ofSeq");
			FSharpUtils.NativeFieldInfoPtr__mapType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "_mapType");
			FSharpUtils.NativeFieldInfoPtr_field_Private_Assembly_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<FSharpCoreAssembly>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<IsUnion>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<GetUnionCases>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<PreComputeUnionTagReader>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<PreComputeUnionReader>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<PreComputeUnionConstructor>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<GetUnionCaseInfoDeclaringType>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<GetUnionCaseInfoName>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<GetUnionCaseInfoTag>k__BackingField");
			FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<GetUnionCaseInfoFields>k__BackingField");
			FSharpUtils.NativeMethodInfoPtr__ctor_Private_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664068);
			FSharpUtils.NativeMethodInfoPtr_get_Instance_Public_Static_get_FSharpUtils_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664069);
			FSharpUtils.NativeMethodInfoPtr_set_FSharpCoreAssembly_Private_set_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664070);
			FSharpUtils.NativeMethodInfoPtr_get_IsUnion_Public_get_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664071);
			FSharpUtils.NativeMethodInfoPtr_set_IsUnion_Private_set_Void_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664072);
			FSharpUtils.NativeMethodInfoPtr_get_GetUnionCases_Public_get_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664073);
			FSharpUtils.NativeMethodInfoPtr_set_GetUnionCases_Private_set_Void_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664074);
			FSharpUtils.NativeMethodInfoPtr_get_PreComputeUnionTagReader_Public_get_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664075);
			FSharpUtils.NativeMethodInfoPtr_set_PreComputeUnionTagReader_Private_set_Void_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664076);
			FSharpUtils.NativeMethodInfoPtr_get_PreComputeUnionReader_Public_get_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664077);
			FSharpUtils.NativeMethodInfoPtr_set_PreComputeUnionReader_Private_set_Void_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664078);
			FSharpUtils.NativeMethodInfoPtr_get_PreComputeUnionConstructor_Public_get_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664079);
			FSharpUtils.NativeMethodInfoPtr_set_PreComputeUnionConstructor_Private_set_Void_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664080);
			FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoDeclaringType_Public_get_Func_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664081);
			FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoDeclaringType_Private_set_Void_Func_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664082);
			FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoName_Public_get_Func_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664083);
			FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoName_Private_set_Void_Func_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664084);
			FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoTag_Public_get_Func_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664085);
			FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoTag_Private_set_Void_Func_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664086);
			FSharpUtils.NativeMethodInfoPtr_get_GetUnionCaseInfoFields_Public_get_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664087);
			FSharpUtils.NativeMethodInfoPtr_set_GetUnionCaseInfoFields_Private_set_Void_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664088);
			FSharpUtils.NativeMethodInfoPtr_EnsureInitialized_Public_Static_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664089);
			FSharpUtils.NativeMethodInfoPtr_GetMethodWithNonPublicFallback_Private_Static_MethodInfo_Type_String_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664090);
			FSharpUtils.NativeMethodInfoPtr_CreateFSharpFuncCall_Private_Static_MethodCall_2_Object_Object_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664091);
			FSharpUtils.NativeMethodInfoPtr_CreateSeq_Public_ObjectConstructor_1_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664092);
			FSharpUtils.NativeMethodInfoPtr_CreateMap_Public_ObjectConstructor_1_Object_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664093);
			FSharpUtils.NativeMethodInfoPtr_BuildMapCreator_Public_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, 100664094);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00002B3B File Offset: 0x00000D3B
		public FSharpUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00023564 File Offset: 0x00021764
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x0002358F File Offset: 0x0002178F
		public unsafe static Object Lock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FSharpUtils.NativeFieldInfoPtr_Lock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FSharpUtils.NativeFieldInfoPtr_Lock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x000235A4 File Offset: 0x000217A4
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x000235CF File Offset: 0x000217CF
		public unsafe static FSharpUtils _instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FSharpUtils.NativeFieldInfoPtr__instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FSharpUtils>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FSharpUtils.NativeFieldInfoPtr__instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x000235E4 File Offset: 0x000217E4
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00023618 File Offset: 0x00021818
		public unsafe MethodInfo _ofSeq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr__ofSeq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr__ofSeq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00023640 File Offset: 0x00021840
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00023674 File Offset: 0x00021874
		public unsafe Type _mapType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr__mapType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr__mapType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0002369C File Offset: 0x0002189C
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x000236D0 File Offset: 0x000218D0
		public unsafe Assembly field_Private_Assembly_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Assembly_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Assembly_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x000236F8 File Offset: 0x000218F8
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x0002372C File Offset: 0x0002192C
		public unsafe MethodCall<Object, Object> field_Private_MethodCall_2_Object_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x00023754 File Offset: 0x00021954
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x00023788 File Offset: 0x00021988
		public unsafe MethodCall<Object, Object> field_Private_MethodCall_2_Object_Object_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x000237B0 File Offset: 0x000219B0
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x000237E4 File Offset: 0x000219E4
		public unsafe MethodCall<Object, Object> field_Private_MethodCall_2_Object_Object_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0002380C File Offset: 0x00021A0C
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x00023840 File Offset: 0x00021A40
		public unsafe MethodCall<Object, Object> field_Private_MethodCall_2_Object_Object_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00023868 File Offset: 0x00021A68
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x0002389C File Offset: 0x00021A9C
		public unsafe MethodCall<Object, Object> field_Private_MethodCall_2_Object_Object_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_4);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_4), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x000238C4 File Offset: 0x00021AC4
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x000238F8 File Offset: 0x00021AF8
		public unsafe Func<Object, Object> field_Private_Func_2_Object_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00023920 File Offset: 0x00021B20
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00023954 File Offset: 0x00021B54
		public unsafe Func<Object, Object> field_Private_Func_2_Object_Object_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0002397C File Offset: 0x00021B7C
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x000239B0 File Offset: 0x00021BB0
		public unsafe Func<Object, Object> field_Private_Func_2_Object_Object_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_Func_2_Object_Object_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x000239D8 File Offset: 0x00021BD8
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00023A0C File Offset: 0x00021C0C
		public unsafe MethodCall<Object, Object> field_Private_MethodCall_2_Object_Object_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_5);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_5), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeFieldInfoPtr_Lock;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeFieldInfoPtr__ofSeq;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr__mapType;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Assembly_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_1;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_2;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_3;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_4;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_Object_Object_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_Object_Object_1;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_Object_Object_2;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodCall_2_Object_Object_5;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Assembly_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_FSharpUtils_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_set_FSharpCoreAssembly_Private_set_Void_Assembly_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUnion_Public_get_MethodCall_2_Object_Object_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_set_IsUnion_Private_set_Void_MethodCall_2_Object_Object_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_get_GetUnionCases_Public_get_MethodCall_2_Object_Object_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_set_GetUnionCases_Private_set_Void_MethodCall_2_Object_Object_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_get_PreComputeUnionTagReader_Public_get_MethodCall_2_Object_Object_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_set_PreComputeUnionTagReader_Private_set_Void_MethodCall_2_Object_Object_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_get_PreComputeUnionReader_Public_get_MethodCall_2_Object_Object_0;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr_set_PreComputeUnionReader_Private_set_Void_MethodCall_2_Object_Object_0;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_get_PreComputeUnionConstructor_Public_get_MethodCall_2_Object_Object_0;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_set_PreComputeUnionConstructor_Private_set_Void_MethodCall_2_Object_Object_0;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_get_GetUnionCaseInfoDeclaringType_Public_get_Func_2_Object_Object_0;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_set_GetUnionCaseInfoDeclaringType_Private_set_Void_Func_2_Object_Object_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_get_GetUnionCaseInfoName_Public_get_Func_2_Object_Object_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_set_GetUnionCaseInfoName_Private_set_Void_Func_2_Object_Object_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_get_GetUnionCaseInfoTag_Public_get_Func_2_Object_Object_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_set_GetUnionCaseInfoTag_Private_set_Void_Func_2_Object_Object_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_get_GetUnionCaseInfoFields_Public_get_MethodCall_2_Object_Object_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_set_GetUnionCaseInfoFields_Private_set_Void_MethodCall_2_Object_Object_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_EnsureInitialized_Public_Static_Void_Assembly_0;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodWithNonPublicFallback_Private_Static_MethodInfo_Type_String_BindingFlags_0;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_CreateFSharpFuncCall_Private_Static_MethodCall_2_Object_Object_Type_String_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_CreateSeq_Public_ObjectConstructor_1_Object_Type_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_CreateMap_Public_ObjectConstructor_1_Object_Type_Type_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_BuildMapCreator_Public_ObjectConstructor_1_Object_0;

		// Token: 0x0200007A RID: 122
		[ObfuscatedName("Newtonsoft.Json.Utilities.FSharpUtils/<>c__55`2")]
		[Serializable]
		public sealed class __c__55<TKey, TValue> : Object
		{
			// Token: 0x06000658 RID: 1624 RVA: 0x00023A34 File Offset: 0x00021C34
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__55()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FSharpUtils.__c__55<TKey, TValue>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.__c__55<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000659 RID: 1625 RVA: 0x00023A80 File Offset: 0x00021C80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885192, XrefRangeEnd = 885194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Tuple<TKey, TValue> _BuildMapCreator_b__55_1(KeyValuePair<TKey, TValue> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.__c__55<TKey, TValue>.NativeMethodInfoPtr__BuildMapCreator_b__55_1_Internal_Tuple_2_TKey_TValue_KeyValuePair_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tuple<TKey, TValue>>(intPtr3) : null;
				}
			}

			// Token: 0x0600065A RID: 1626 RVA: 0x00023AF4 File Offset: 0x00021CF4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__55()
			{
				Il2CppClassPointerStore<FSharpUtils.__c__55<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<>c__55`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FSharpUtils.__c__55<TKey, TValue>>.NativeClassPtr);
				FSharpUtils.__c__55<TKey, TValue>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils.__c__55<TKey, TValue>>.NativeClassPtr, "<>9");
				FSharpUtils.__c__55<TKey, TValue>.NativeFieldInfoPtr___9__55_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils.__c__55<TKey, TValue>>.NativeClassPtr, "<>9__55_1");
				FSharpUtils.__c__55<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils.__c__55<TKey, TValue>>.NativeClassPtr, 100664097);
				FSharpUtils.__c__55<TKey, TValue>.NativeMethodInfoPtr__BuildMapCreator_b__55_1_Internal_Tuple_2_TKey_TValue_KeyValuePair_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils.__c__55<TKey, TValue>>.NativeClassPtr, 100664098);
			}

			// Token: 0x0600065B RID: 1627 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__55(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x0600065C RID: 1628 RVA: 0x00023BBC File Offset: 0x00021DBC
			// (set) Token: 0x0600065D RID: 1629 RVA: 0x00023BE7 File Offset: 0x00021DE7
			public unsafe static FSharpUtils.__c__55<TKey, TValue> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FSharpUtils.__c__55<TKey, TValue>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FSharpUtils.__c__55<TKey, TValue>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FSharpUtils.__c__55<TKey, TValue>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x0600065E RID: 1630 RVA: 0x00023BFC File Offset: 0x00021DFC
			// (set) Token: 0x0600065F RID: 1631 RVA: 0x00023C27 File Offset: 0x00021E27
			public unsafe static Func<KeyValuePair<TKey, TValue>, Tuple<TKey, TValue>> __9__55_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FSharpUtils.__c__55<TKey, TValue>.NativeFieldInfoPtr___9__55_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<TKey, TValue>, Tuple<TKey, TValue>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FSharpUtils.__c__55<TKey, TValue>.NativeFieldInfoPtr___9__55_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400052D RID: 1325
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400052E RID: 1326
			private static readonly IntPtr NativeFieldInfoPtr___9__55_1;

			// Token: 0x0400052F RID: 1327
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000530 RID: 1328
			private static readonly IntPtr NativeMethodInfoPtr__BuildMapCreator_b__55_1_Internal_Tuple_2_TKey_TValue_KeyValuePair_2_TKey_TValue_0;
		}

		// Token: 0x0200007B RID: 123
		[ObfuscatedName("Newtonsoft.Json.Utilities.FSharpUtils/<>c__DisplayClass52_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique : Object
		{
			// Token: 0x06000660 RID: 1632 RVA: 0x00023C3C File Offset: 0x00021E3C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000661 RID: 1633 RVA: 0x00023C88 File Offset: 0x00021E88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885194, XrefRangeEnd = 885200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateFSharpFuncCall_b__0(Object target, Il2CppReferenceArray<Object> args)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeMethodInfoPtr__CreateFSharpFuncCall_b__0_Internal_Object_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x00023D10 File Offset: 0x00021F10
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique()
			{
				Il2CppClassPointerStore<FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<>c__DisplayClass52_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique>.NativeClassPtr);
				FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeFieldInfoPtr_call = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique>.NativeClassPtr, "call");
				FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeFieldInfoPtr_invoke = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique>.NativeClassPtr, "invoke");
				FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique>.NativeClassPtr, 100664099);
				FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeMethodInfoPtr__CreateFSharpFuncCall_b__0_Internal_Object_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique>.NativeClassPtr, 100664100);
			}

			// Token: 0x06000663 RID: 1635 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D4 RID: 468
			// (get) Token: 0x06000664 RID: 1636 RVA: 0x00023D8C File Offset: 0x00021F8C
			// (set) Token: 0x06000665 RID: 1637 RVA: 0x00023DC0 File Offset: 0x00021FC0
			public unsafe MethodCall<Object, Object> call
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeFieldInfoPtr_call);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeFieldInfoPtr_call), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D5 RID: 469
			// (get) Token: 0x06000666 RID: 1638 RVA: 0x00023DE8 File Offset: 0x00021FE8
			// (set) Token: 0x06000667 RID: 1639 RVA: 0x00023E1C File Offset: 0x0002201C
			public unsafe MethodCall<Object, Object> invoke
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeFieldInfoPtr_invoke);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObinMe2ObObUnique.NativeFieldInfoPtr_invoke), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000531 RID: 1329
			private static readonly IntPtr NativeFieldInfoPtr_call;

			// Token: 0x04000532 RID: 1330
			private static readonly IntPtr NativeFieldInfoPtr_invoke;

			// Token: 0x04000533 RID: 1331
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000534 RID: 1332
			private static readonly IntPtr NativeMethodInfoPtr__CreateFSharpFuncCall_b__0_Internal_Object_Object_Il2CppReferenceArray_1_Object_0;
		}

		// Token: 0x0200007C RID: 124
		[ObfuscatedName("Newtonsoft.Json.Utilities.FSharpUtils/<>c__DisplayClass55_0`2")]
		public sealed class __c__DisplayClass55_0<TKey, TValue> : Object
		{
			// Token: 0x06000668 RID: 1640 RVA: 0x00023E44 File Offset: 0x00022044
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass55_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FSharpUtils.__c__DisplayClass55_0<TKey, TValue>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.__c__DisplayClass55_0<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000669 RID: 1641 RVA: 0x00023E90 File Offset: 0x00022090
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885200, XrefRangeEnd = 885228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _BuildMapCreator_b__0(Il2CppReferenceArray<Object> args)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpUtils.__c__DisplayClass55_0<TKey, TValue>.NativeMethodInfoPtr__BuildMapCreator_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600066A RID: 1642 RVA: 0x00023F00 File Offset: 0x00022100
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass55_0()
			{
				Il2CppClassPointerStore<FSharpUtils.__c__DisplayClass55_0<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr, "<>c__DisplayClass55_0`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FSharpUtils.__c__DisplayClass55_0<TKey, TValue>>.NativeClassPtr);
				FSharpUtils.__c__DisplayClass55_0<TKey, TValue>.NativeFieldInfoPtr_ctorDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpUtils.__c__DisplayClass55_0<TKey, TValue>>.NativeClassPtr, "ctorDelegate");
				FSharpUtils.__c__DisplayClass55_0<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils.__c__DisplayClass55_0<TKey, TValue>>.NativeClassPtr, 100664101);
				FSharpUtils.__c__DisplayClass55_0<TKey, TValue>.NativeMethodInfoPtr__BuildMapCreator_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpUtils.__c__DisplayClass55_0<TKey, TValue>>.NativeClassPtr, 100664102);
			}

			// Token: 0x0600066B RID: 1643 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass55_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x0600066C RID: 1644 RVA: 0x00023FB4 File Offset: 0x000221B4
			// (set) Token: 0x0600066D RID: 1645 RVA: 0x00023FE8 File Offset: 0x000221E8
			public unsafe ObjectConstructor<Object> ctorDelegate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.__c__DisplayClass55_0<TKey, TValue>.NativeFieldInfoPtr_ctorDelegate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpUtils.__c__DisplayClass55_0<TKey, TValue>.NativeFieldInfoPtr_ctorDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000535 RID: 1333
			private static readonly IntPtr NativeFieldInfoPtr_ctorDelegate;

			// Token: 0x04000536 RID: 1334
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000537 RID: 1335
			private static readonly IntPtr NativeMethodInfoPtr__BuildMapCreator_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0;
		}

		// Token: 0x0200007D RID: 125
		private sealed class MethodInfoStoreGeneric_BuildMapCreator_Public_ObjectConstructor_1_Object_0<TKey, TValue>
		{
			// Token: 0x04000538 RID: 1336
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(FSharpUtils.NativeMethodInfoPtr_BuildMapCreator_Public_ObjectConstructor_1_Object_0, Il2CppClassPointerStore<FSharpUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}
	}
}
