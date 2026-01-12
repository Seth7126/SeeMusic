using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Runtime.Remoting.Contexts;
using Il2CppSystem.Runtime.Remoting.Messaging;
using Il2CppSystem.Security.Policy;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x020001F0 RID: 496
	public sealed class AppDomain : MarshalByRefObject
	{
		// Token: 0x06001856 RID: 6230 RVA: 0x00095F0C File Offset: 0x0009410C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAppXModel()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_IsAppXModel_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00095F50 File Offset: 0x00094150
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppDomain()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppDomain>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x00095F9C File Offset: 0x0009419C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281071, RefRangeEnd = 1281072, XrefRangeStart = 1281070, XrefRangeEnd = 1281071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string getFriendlyName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_getFriendlyName_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x00095FE8 File Offset: 0x000941E8
		public unsafe string FriendlyName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1281071, RefRangeEnd = 1281072, XrefRangeStart = 1281071, XrefRangeEnd = 1281072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_get_FriendlyName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x00096034 File Offset: 0x00094234
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1281073, RefRangeEnd = 1281091, XrefRangeStart = 1281072, XrefRangeEnd = 1281073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AppDomain getCurDomain()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_getCurDomain_Private_Static_AppDomain_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppDomain>(intPtr3) : null;
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x0009607C File Offset: 0x0009427C
		public unsafe static AppDomain CurrentDomain
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1281073, RefRangeEnd = 1281091, XrefRangeStart = 1281073, XrefRangeEnd = 1281091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_get_CurrentDomain_Public_Static_get_AppDomain_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppDomain>(intPtr3) : null;
			}
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x000960C4 File Offset: 0x000942C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281091, XrefRangeEnd = 1281092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Assembly> GetAssemblies(bool refOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref refOnly;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_GetAssemblies_Private_Il2CppReferenceArray_1_Assembly_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Assembly>>(intPtr3) : null;
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0009612C File Offset: 0x0009432C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1281093, RefRangeEnd = 1281100, XrefRangeStart = 1281092, XrefRangeEnd = 1281093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Assembly> GetAssemblies()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_GetAssemblies_Public_Virtual_Final_New_Il2CppReferenceArray_1_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Assembly>>(intPtr3) : null;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x00096184 File Offset: 0x00094384
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281101, RefRangeEnd = 1281102, XrefRangeStart = 1281100, XrefRangeEnd = 1281101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetData(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_GetData_Public_Virtual_Final_New_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000961F4 File Offset: 0x000943F4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object InitializeLifetimeService()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InitializeLifetimeService_Public_Virtual_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0009624C File Offset: 0x0009444C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281102, XrefRangeEnd = 1281103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly LoadAssembly(string assemblyRef, Evidence securityEvidence, bool refOnly, ref StackCrawlMark stackMark)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyRef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(securityEvidence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref refOnly;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_LoadAssembly_Internal_Assembly_String_Evidence_Boolean_byref_StackCrawlMark_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x000962F8 File Offset: 0x000944F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281104, RefRangeEnd = 1281105, XrefRangeStart = 1281103, XrefRangeEnd = 1281104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly Load(AssemblyName assemblyRef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyRef);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_AssemblyName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x00096368 File Offset: 0x00094568
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281127, RefRangeEnd = 1281128, XrefRangeStart = 1281105, XrefRangeEnd = 1281127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly Load(AssemblyName assemblyRef, Evidence assemblySecurity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyRef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assemblySecurity);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_AssemblyName_Evidence_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000963F0 File Offset: 0x000945F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281130, RefRangeEnd = 1281131, XrefRangeStart = 1281128, XrefRangeEnd = 1281130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly Load(string assemblyString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x00096460 File Offset: 0x00094660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281133, RefRangeEnd = 1281134, XrefRangeStart = 1281131, XrefRangeEnd = 1281133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly Load(string assemblyString, Evidence assemblySecurity, bool refonly, ref StackCrawlMark stackMark)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assemblySecurity);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref refonly;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_Load_Internal_Assembly_String_Evidence_Boolean_byref_StackCrawlMark_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x0009650C File Offset: 0x0009470C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281134, XrefRangeEnd = 1281135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AppDomain InternalSetDomainByID(int domain_id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domain_id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalSetDomainByID_Private_Static_AppDomain_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppDomain>(intPtr3) : null;
			}
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x00096568 File Offset: 0x00094768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281135, XrefRangeEnd = 1281136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AppDomain InternalSetDomain(AppDomain context)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalSetDomain_Private_Static_AppDomain_AppDomain_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppDomain>(intPtr3) : null;
			}
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x000965C8 File Offset: 0x000947C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281136, XrefRangeEnd = 1281137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalPushDomainRefByID(int domain_id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domain_id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalPushDomainRefByID_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x00096610 File Offset: 0x00094810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281137, XrefRangeEnd = 1281138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalPopDomainRef()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalPopDomainRef_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x00096644 File Offset: 0x00094844
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1281139, RefRangeEnd = 1281157, XrefRangeStart = 1281138, XrefRangeEnd = 1281139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Context InternalSetContext(Context context)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalSetContext_Internal_Static_Context_Context_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000966A4 File Offset: 0x000948A4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1281158, RefRangeEnd = 1281163, XrefRangeStart = 1281157, XrefRangeEnd = 1281158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Context InternalGetContext()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalGetContext_Internal_Static_Context_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000966EC File Offset: 0x000948EC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1281158, RefRangeEnd = 1281163, XrefRangeStart = 1281158, XrefRangeEnd = 1281163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Context InternalGetDefaultContext()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalGetDefaultContext_Internal_Static_Context_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x00096734 File Offset: 0x00094934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281163, XrefRangeEnd = 1281164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InternalGetProcessGuid(string newguid)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newguid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalGetProcessGuid_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x00096788 File Offset: 0x00094988
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281175, RefRangeEnd = 1281176, XrefRangeStart = 1281164, XrefRangeEnd = 1281175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object InvokeInDomainByID(int domain_id, MethodInfo method, Object obj, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domain_id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InvokeInDomainByID_Internal_Static_Object_Int32_MethodInfo_Object_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0009682C File Offset: 0x00094A2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281185, RefRangeEnd = 1281186, XrefRangeStart = 1281176, XrefRangeEnd = 1281185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetProcessGuid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_GetProcessGuid_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x00096868 File Offset: 0x00094A68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InternalIsFinalizingForUnload(int domain_id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domain_id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_InternalIsFinalizingForUnload_Private_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x000968BC File Offset: 0x00094ABC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281188, RefRangeEnd = 1281189, XrefRangeStart = 1281186, XrefRangeEnd = 1281188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsFinalizingForUnload()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_IsFinalizingForUnload_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x0009690C File Offset: 0x00094B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281189, XrefRangeEnd = 1281190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int getDomainID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_getDomainID_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x0009695C File Offset: 0x00094B5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281071, RefRangeEnd = 1281072, XrefRangeStart = 1281071, XrefRangeEnd = 1281072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x000969A8 File Offset: 0x00094BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281190, XrefRangeEnd = 1281194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoAssemblyLoad(Assembly assembly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_DoAssemblyLoad_Private_Void_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x00096A04 File Offset: 0x00094C04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281194, XrefRangeEnd = 1281242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly DoAssemblyResolve(string name, Assembly requestingAssembly, bool refonly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requestingAssembly);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref refonly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_DoAssemblyResolve_Private_Assembly_String_Assembly_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x00096A9C File Offset: 0x00094C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281242, XrefRangeEnd = 1281280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Assembly DoTypeResolve(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_DoTypeResolve_Internal_Assembly_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x00096B0C File Offset: 0x00094D0C
		[CallerCount(0)]
		public unsafe void DoDomainUnload()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_DoDomainUnload_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x00096B50 File Offset: 0x00094D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281280, XrefRangeEnd = 1281293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetMarshalledDomainObjRef()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_GetMarshalledDomainObjRef_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x00096BA8 File Offset: 0x00094DA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281313, RefRangeEnd = 1281314, XrefRangeStart = 1281293, XrefRangeEnd = 1281313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessMessageInDomain(Il2CppStructArray<byte> arrRequest, CADMethodCallMessage cadMsg, out Il2CppStructArray<byte> arrResponse, out CADMethodReturnMessage cadMrm)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arrRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cadMsg);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_ProcessMessageInDomain_Internal_Void_Il2CppStructArray_1_Byte_CADMethodCallMessage_byref_Il2CppStructArray_1_Byte_byref_CADMethodReturnMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			arrResponse = ((intPtr5 == 0) ? null : new Il2CppStructArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			cadMrm = ((intPtr6 == 0) ? null : new CADMethodReturnMessage(intPtr6));
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x00096C78 File Offset: 0x00094E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281314, XrefRangeEnd = 1281318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_DomainUnload(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_add_DomainUnload_Public_Virtual_Final_New_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x00096CD4 File Offset: 0x00094ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281318, XrefRangeEnd = 1281322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_DomainUnload(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_remove_DomainUnload_Public_Virtual_Final_New_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x00096D30 File Offset: 0x00094F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281326, RefRangeEnd = 1281327, XrefRangeStart = 1281322, XrefRangeEnd = 1281326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ProcessExit(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_add_ProcessExit_Public_Virtual_Final_New_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x00096D8C File Offset: 0x00094F8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281331, RefRangeEnd = 1281332, XrefRangeStart = 1281327, XrefRangeEnd = 1281331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ProcessExit(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_remove_ProcessExit_Public_Virtual_Final_New_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x00096DE8 File Offset: 0x00094FE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281336, RefRangeEnd = 1281337, XrefRangeStart = 1281332, XrefRangeEnd = 1281336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_UnhandledException(UnhandledExceptionEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_add_UnhandledException_Public_Virtual_Final_New_add_Void_UnhandledExceptionEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00096E44 File Offset: 0x00095044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281337, XrefRangeEnd = 1281341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_UnhandledException(UnhandledExceptionEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_remove_UnhandledException_Public_Virtual_Final_New_rem_Void_UnhandledExceptionEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x00096EA0 File Offset: 0x000950A0
		public unsafe bool IsHomogenous
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_get_IsHomogenous_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x00096EF0 File Offset: 0x000950F0
		public unsafe bool IsFullyTrusted
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomain.NativeMethodInfoPtr_get_IsFullyTrusted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x00096F40 File Offset: 0x00095140
		// Note: this type is marked as 'beforefieldinit'.
		static AppDomain()
		{
			Il2CppClassPointerStore<AppDomain>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AppDomain");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppDomain>.NativeClassPtr);
			AppDomain.NativeFieldInfoPtr__mono_app_domain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_mono_app_domain");
			AppDomain.NativeFieldInfoPtr__process_guid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_process_guid");
			AppDomain.NativeFieldInfoPtr_type_resolve_in_progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "type_resolve_in_progress");
			AppDomain.NativeFieldInfoPtr_assembly_resolve_in_progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "assembly_resolve_in_progress");
			AppDomain.NativeFieldInfoPtr_assembly_resolve_in_progress_refonly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "assembly_resolve_in_progress_refonly");
			AppDomain.NativeFieldInfoPtr__evidence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_evidence");
			AppDomain.NativeFieldInfoPtr__granted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_granted");
			AppDomain.NativeFieldInfoPtr__principalPolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_principalPolicy");
			AppDomain.NativeFieldInfoPtr_AssemblyLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "AssemblyLoad");
			AppDomain.NativeFieldInfoPtr_AssemblyResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "AssemblyResolve");
			AppDomain.NativeFieldInfoPtr_DomainUnload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "DomainUnload");
			AppDomain.NativeFieldInfoPtr_ProcessExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "ProcessExit");
			AppDomain.NativeFieldInfoPtr_ResourceResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "ResourceResolve");
			AppDomain.NativeFieldInfoPtr_TypeResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "TypeResolve");
			AppDomain.NativeFieldInfoPtr_UnhandledException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "UnhandledException");
			AppDomain.NativeFieldInfoPtr_FirstChanceException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "FirstChanceException");
			AppDomain.NativeFieldInfoPtr__domain_manager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_domain_manager");
			AppDomain.NativeFieldInfoPtr_ReflectionOnlyAssemblyResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "ReflectionOnlyAssemblyResolve");
			AppDomain.NativeFieldInfoPtr__activation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_activation");
			AppDomain.NativeFieldInfoPtr__applicationIdentity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "_applicationIdentity");
			AppDomain.NativeFieldInfoPtr_compatibility_switch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, "compatibility_switch");
			AppDomain.NativeMethodInfoPtr_IsAppXModel_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667158);
			AppDomain.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667159);
			AppDomain.NativeMethodInfoPtr_getFriendlyName_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667160);
			AppDomain.NativeMethodInfoPtr_get_FriendlyName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667161);
			AppDomain.NativeMethodInfoPtr_getCurDomain_Private_Static_AppDomain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667162);
			AppDomain.NativeMethodInfoPtr_get_CurrentDomain_Public_Static_get_AppDomain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667163);
			AppDomain.NativeMethodInfoPtr_GetAssemblies_Private_Il2CppReferenceArray_1_Assembly_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667164);
			AppDomain.NativeMethodInfoPtr_GetAssemblies_Public_Virtual_Final_New_Il2CppReferenceArray_1_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667165);
			AppDomain.NativeMethodInfoPtr_GetData_Public_Virtual_Final_New_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667166);
			AppDomain.NativeMethodInfoPtr_InitializeLifetimeService_Public_Virtual_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667167);
			AppDomain.NativeMethodInfoPtr_LoadAssembly_Internal_Assembly_String_Evidence_Boolean_byref_StackCrawlMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667168);
			AppDomain.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667169);
			AppDomain.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_AssemblyName_Evidence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667170);
			AppDomain.NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667171);
			AppDomain.NativeMethodInfoPtr_Load_Internal_Assembly_String_Evidence_Boolean_byref_StackCrawlMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667172);
			AppDomain.NativeMethodInfoPtr_InternalSetDomainByID_Private_Static_AppDomain_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667173);
			AppDomain.NativeMethodInfoPtr_InternalSetDomain_Private_Static_AppDomain_AppDomain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667174);
			AppDomain.NativeMethodInfoPtr_InternalPushDomainRefByID_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667175);
			AppDomain.NativeMethodInfoPtr_InternalPopDomainRef_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667176);
			AppDomain.NativeMethodInfoPtr_InternalSetContext_Internal_Static_Context_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667177);
			AppDomain.NativeMethodInfoPtr_InternalGetContext_Internal_Static_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667178);
			AppDomain.NativeMethodInfoPtr_InternalGetDefaultContext_Internal_Static_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667179);
			AppDomain.NativeMethodInfoPtr_InternalGetProcessGuid_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667180);
			AppDomain.NativeMethodInfoPtr_InvokeInDomainByID_Internal_Static_Object_Int32_MethodInfo_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667181);
			AppDomain.NativeMethodInfoPtr_GetProcessGuid_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667182);
			AppDomain.NativeMethodInfoPtr_InternalIsFinalizingForUnload_Private_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667183);
			AppDomain.NativeMethodInfoPtr_IsFinalizingForUnload_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667184);
			AppDomain.NativeMethodInfoPtr_getDomainID_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667185);
			AppDomain.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667186);
			AppDomain.NativeMethodInfoPtr_DoAssemblyLoad_Private_Void_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667187);
			AppDomain.NativeMethodInfoPtr_DoAssemblyResolve_Private_Assembly_String_Assembly_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667188);
			AppDomain.NativeMethodInfoPtr_DoTypeResolve_Internal_Assembly_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667189);
			AppDomain.NativeMethodInfoPtr_DoDomainUnload_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667190);
			AppDomain.NativeMethodInfoPtr_GetMarshalledDomainObjRef_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667191);
			AppDomain.NativeMethodInfoPtr_ProcessMessageInDomain_Internal_Void_Il2CppStructArray_1_Byte_CADMethodCallMessage_byref_Il2CppStructArray_1_Byte_byref_CADMethodReturnMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667192);
			AppDomain.NativeMethodInfoPtr_add_DomainUnload_Public_Virtual_Final_New_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667193);
			AppDomain.NativeMethodInfoPtr_remove_DomainUnload_Public_Virtual_Final_New_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667194);
			AppDomain.NativeMethodInfoPtr_add_ProcessExit_Public_Virtual_Final_New_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667195);
			AppDomain.NativeMethodInfoPtr_remove_ProcessExit_Public_Virtual_Final_New_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667196);
			AppDomain.NativeMethodInfoPtr_add_UnhandledException_Public_Virtual_Final_New_add_Void_UnhandledExceptionEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667197);
			AppDomain.NativeMethodInfoPtr_remove_UnhandledException_Public_Virtual_Final_New_rem_Void_UnhandledExceptionEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667198);
			AppDomain.NativeMethodInfoPtr_get_IsHomogenous_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667199);
			AppDomain.NativeMethodInfoPtr_get_IsFullyTrusted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomain>.NativeClassPtr, 100667200);
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public AppDomain(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x00097470 File Offset: 0x00095670
		// (set) Token: 0x06001884 RID: 6276 RVA: 0x00097498 File Offset: 0x00095698
		public unsafe IntPtr _mono_app_domain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__mono_app_domain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__mono_app_domain)) = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x000974BC File Offset: 0x000956BC
		// (set) Token: 0x06001886 RID: 6278 RVA: 0x000974DC File Offset: 0x000956DC
		public unsafe static string _process_guid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AppDomain.NativeFieldInfoPtr__process_guid, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppDomain.NativeFieldInfoPtr__process_guid, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x000974F4 File Offset: 0x000956F4
		// (set) Token: 0x06001888 RID: 6280 RVA: 0x0009751F File Offset: 0x0009571F
		public unsafe static Dictionary<string, Object> type_resolve_in_progress
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AppDomain.NativeFieldInfoPtr_type_resolve_in_progress, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppDomain.NativeFieldInfoPtr_type_resolve_in_progress, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x00097534 File Offset: 0x00095734
		// (set) Token: 0x0600188A RID: 6282 RVA: 0x0009755F File Offset: 0x0009575F
		public unsafe static Dictionary<string, Object> assembly_resolve_in_progress
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AppDomain.NativeFieldInfoPtr_assembly_resolve_in_progress, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppDomain.NativeFieldInfoPtr_assembly_resolve_in_progress, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x00097574 File Offset: 0x00095774
		// (set) Token: 0x0600188C RID: 6284 RVA: 0x0009759F File Offset: 0x0009579F
		public unsafe static Dictionary<string, Object> assembly_resolve_in_progress_refonly
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AppDomain.NativeFieldInfoPtr_assembly_resolve_in_progress_refonly, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppDomain.NativeFieldInfoPtr_assembly_resolve_in_progress_refonly, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x000975B4 File Offset: 0x000957B4
		// (set) Token: 0x0600188E RID: 6286 RVA: 0x000975E8 File Offset: 0x000957E8
		public unsafe Object _evidence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__evidence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__evidence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600188F RID: 6287 RVA: 0x00097610 File Offset: 0x00095810
		// (set) Token: 0x06001890 RID: 6288 RVA: 0x00097644 File Offset: 0x00095844
		public unsafe Object _granted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__granted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__granted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x0009766C File Offset: 0x0009586C
		// (set) Token: 0x06001892 RID: 6290 RVA: 0x00097694 File Offset: 0x00095894
		public unsafe int _principalPolicy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__principalPolicy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__principalPolicy)) = value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x000976B8 File Offset: 0x000958B8
		// (set) Token: 0x06001894 RID: 6292 RVA: 0x000976EC File Offset: 0x000958EC
		public unsafe AssemblyLoadEventHandler AssemblyLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_AssemblyLoad);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssemblyLoadEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_AssemblyLoad), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x00097714 File Offset: 0x00095914
		// (set) Token: 0x06001896 RID: 6294 RVA: 0x00097748 File Offset: 0x00095948
		public unsafe ResolveEventHandler AssemblyResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_AssemblyResolve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResolveEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_AssemblyResolve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x00097770 File Offset: 0x00095970
		// (set) Token: 0x06001898 RID: 6296 RVA: 0x000977A4 File Offset: 0x000959A4
		public unsafe EventHandler DomainUnload
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_DomainUnload);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_DomainUnload), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x000977CC File Offset: 0x000959CC
		// (set) Token: 0x0600189A RID: 6298 RVA: 0x00097800 File Offset: 0x00095A00
		public unsafe EventHandler ProcessExit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_ProcessExit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_ProcessExit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x00097828 File Offset: 0x00095A28
		// (set) Token: 0x0600189C RID: 6300 RVA: 0x0009785C File Offset: 0x00095A5C
		public unsafe ResolveEventHandler ResourceResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_ResourceResolve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResolveEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_ResourceResolve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x00097884 File Offset: 0x00095A84
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x000978B8 File Offset: 0x00095AB8
		public unsafe ResolveEventHandler TypeResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_TypeResolve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResolveEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_TypeResolve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x000978E0 File Offset: 0x00095AE0
		// (set) Token: 0x060018A0 RID: 6304 RVA: 0x00097914 File Offset: 0x00095B14
		public unsafe UnhandledExceptionEventHandler UnhandledException
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_UnhandledException);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnhandledExceptionEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_UnhandledException), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x0009793C File Offset: 0x00095B3C
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x00097970 File Offset: 0x00095B70
		public unsafe EventHandler<FirstChanceExceptionEventArgs> FirstChanceException
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_FirstChanceException);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<FirstChanceExceptionEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_FirstChanceException), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x00097998 File Offset: 0x00095B98
		// (set) Token: 0x060018A4 RID: 6308 RVA: 0x000979CC File Offset: 0x00095BCC
		public unsafe Object _domain_manager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__domain_manager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__domain_manager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x000979F4 File Offset: 0x00095BF4
		// (set) Token: 0x060018A6 RID: 6310 RVA: 0x00097A28 File Offset: 0x00095C28
		public unsafe ResolveEventHandler ReflectionOnlyAssemblyResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_ReflectionOnlyAssemblyResolve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResolveEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_ReflectionOnlyAssemblyResolve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x00097A50 File Offset: 0x00095C50
		// (set) Token: 0x060018A8 RID: 6312 RVA: 0x00097A84 File Offset: 0x00095C84
		public unsafe Object _activation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__activation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__activation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060018A9 RID: 6313 RVA: 0x00097AAC File Offset: 0x00095CAC
		// (set) Token: 0x060018AA RID: 6314 RVA: 0x00097AE0 File Offset: 0x00095CE0
		public unsafe Object _applicationIdentity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__applicationIdentity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr__applicationIdentity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x00097B08 File Offset: 0x00095D08
		// (set) Token: 0x060018AC RID: 6316 RVA: 0x00097B3C File Offset: 0x00095D3C
		public unsafe List<string> compatibility_switch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_compatibility_switch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomain.NativeFieldInfoPtr_compatibility_switch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016AC RID: 5804
		private static readonly IntPtr NativeFieldInfoPtr__mono_app_domain;

		// Token: 0x040016AD RID: 5805
		private static readonly IntPtr NativeFieldInfoPtr__process_guid;

		// Token: 0x040016AE RID: 5806
		private static readonly IntPtr NativeFieldInfoPtr_type_resolve_in_progress;

		// Token: 0x040016AF RID: 5807
		private static readonly IntPtr NativeFieldInfoPtr_assembly_resolve_in_progress;

		// Token: 0x040016B0 RID: 5808
		private static readonly IntPtr NativeFieldInfoPtr_assembly_resolve_in_progress_refonly;

		// Token: 0x040016B1 RID: 5809
		private static readonly IntPtr NativeFieldInfoPtr__evidence;

		// Token: 0x040016B2 RID: 5810
		private static readonly IntPtr NativeFieldInfoPtr__granted;

		// Token: 0x040016B3 RID: 5811
		private static readonly IntPtr NativeFieldInfoPtr__principalPolicy;

		// Token: 0x040016B4 RID: 5812
		private static readonly IntPtr NativeFieldInfoPtr_AssemblyLoad;

		// Token: 0x040016B5 RID: 5813
		private static readonly IntPtr NativeFieldInfoPtr_AssemblyResolve;

		// Token: 0x040016B6 RID: 5814
		private static readonly IntPtr NativeFieldInfoPtr_DomainUnload;

		// Token: 0x040016B7 RID: 5815
		private static readonly IntPtr NativeFieldInfoPtr_ProcessExit;

		// Token: 0x040016B8 RID: 5816
		private static readonly IntPtr NativeFieldInfoPtr_ResourceResolve;

		// Token: 0x040016B9 RID: 5817
		private static readonly IntPtr NativeFieldInfoPtr_TypeResolve;

		// Token: 0x040016BA RID: 5818
		private static readonly IntPtr NativeFieldInfoPtr_UnhandledException;

		// Token: 0x040016BB RID: 5819
		private static readonly IntPtr NativeFieldInfoPtr_FirstChanceException;

		// Token: 0x040016BC RID: 5820
		private static readonly IntPtr NativeFieldInfoPtr__domain_manager;

		// Token: 0x040016BD RID: 5821
		private static readonly IntPtr NativeFieldInfoPtr_ReflectionOnlyAssemblyResolve;

		// Token: 0x040016BE RID: 5822
		private static readonly IntPtr NativeFieldInfoPtr__activation;

		// Token: 0x040016BF RID: 5823
		private static readonly IntPtr NativeFieldInfoPtr__applicationIdentity;

		// Token: 0x040016C0 RID: 5824
		private static readonly IntPtr NativeFieldInfoPtr_compatibility_switch;

		// Token: 0x040016C1 RID: 5825
		private static readonly IntPtr NativeMethodInfoPtr_IsAppXModel_Internal_Static_Boolean_0;

		// Token: 0x040016C2 RID: 5826
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040016C3 RID: 5827
		private static readonly IntPtr NativeMethodInfoPtr_getFriendlyName_Private_String_0;

		// Token: 0x040016C4 RID: 5828
		private static readonly IntPtr NativeMethodInfoPtr_get_FriendlyName_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040016C5 RID: 5829
		private static readonly IntPtr NativeMethodInfoPtr_getCurDomain_Private_Static_AppDomain_0;

		// Token: 0x040016C6 RID: 5830
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentDomain_Public_Static_get_AppDomain_0;

		// Token: 0x040016C7 RID: 5831
		private static readonly IntPtr NativeMethodInfoPtr_GetAssemblies_Private_Il2CppReferenceArray_1_Assembly_Boolean_0;

		// Token: 0x040016C8 RID: 5832
		private static readonly IntPtr NativeMethodInfoPtr_GetAssemblies_Public_Virtual_Final_New_Il2CppReferenceArray_1_Assembly_0;

		// Token: 0x040016C9 RID: 5833
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_Virtual_Final_New_Object_String_0;

		// Token: 0x040016CA RID: 5834
		private static readonly IntPtr NativeMethodInfoPtr_InitializeLifetimeService_Public_Virtual_Object_0;

		// Token: 0x040016CB RID: 5835
		private static readonly IntPtr NativeMethodInfoPtr_LoadAssembly_Internal_Assembly_String_Evidence_Boolean_byref_StackCrawlMark_0;

		// Token: 0x040016CC RID: 5836
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_AssemblyName_0;

		// Token: 0x040016CD RID: 5837
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_AssemblyName_Evidence_0;

		// Token: 0x040016CE RID: 5838
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Final_New_Assembly_String_0;

		// Token: 0x040016CF RID: 5839
		private static readonly IntPtr NativeMethodInfoPtr_Load_Internal_Assembly_String_Evidence_Boolean_byref_StackCrawlMark_0;

		// Token: 0x040016D0 RID: 5840
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetDomainByID_Private_Static_AppDomain_Int32_0;

		// Token: 0x040016D1 RID: 5841
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetDomain_Private_Static_AppDomain_AppDomain_0;

		// Token: 0x040016D2 RID: 5842
		private static readonly IntPtr NativeMethodInfoPtr_InternalPushDomainRefByID_Internal_Static_Void_Int32_0;

		// Token: 0x040016D3 RID: 5843
		private static readonly IntPtr NativeMethodInfoPtr_InternalPopDomainRef_Internal_Static_Void_0;

		// Token: 0x040016D4 RID: 5844
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetContext_Internal_Static_Context_Context_0;

		// Token: 0x040016D5 RID: 5845
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetContext_Internal_Static_Context_0;

		// Token: 0x040016D6 RID: 5846
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetDefaultContext_Internal_Static_Context_0;

		// Token: 0x040016D7 RID: 5847
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetProcessGuid_Internal_Static_String_String_0;

		// Token: 0x040016D8 RID: 5848
		private static readonly IntPtr NativeMethodInfoPtr_InvokeInDomainByID_Internal_Static_Object_Int32_MethodInfo_Object_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040016D9 RID: 5849
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessGuid_Internal_Static_String_0;

		// Token: 0x040016DA RID: 5850
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsFinalizingForUnload_Private_Static_Boolean_Int32_0;

		// Token: 0x040016DB RID: 5851
		private static readonly IntPtr NativeMethodInfoPtr_IsFinalizingForUnload_Public_Boolean_0;

		// Token: 0x040016DC RID: 5852
		private static readonly IntPtr NativeMethodInfoPtr_getDomainID_Private_Int32_0;

		// Token: 0x040016DD RID: 5853
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040016DE RID: 5854
		private static readonly IntPtr NativeMethodInfoPtr_DoAssemblyLoad_Private_Void_Assembly_0;

		// Token: 0x040016DF RID: 5855
		private static readonly IntPtr NativeMethodInfoPtr_DoAssemblyResolve_Private_Assembly_String_Assembly_Boolean_0;

		// Token: 0x040016E0 RID: 5856
		private static readonly IntPtr NativeMethodInfoPtr_DoTypeResolve_Internal_Assembly_String_0;

		// Token: 0x040016E1 RID: 5857
		private static readonly IntPtr NativeMethodInfoPtr_DoDomainUnload_Private_Void_0;

		// Token: 0x040016E2 RID: 5858
		private static readonly IntPtr NativeMethodInfoPtr_GetMarshalledDomainObjRef_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x040016E3 RID: 5859
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMessageInDomain_Internal_Void_Il2CppStructArray_1_Byte_CADMethodCallMessage_byref_Il2CppStructArray_1_Byte_byref_CADMethodReturnMessage_0;

		// Token: 0x040016E4 RID: 5860
		private static readonly IntPtr NativeMethodInfoPtr_add_DomainUnload_Public_Virtual_Final_New_add_Void_EventHandler_0;

		// Token: 0x040016E5 RID: 5861
		private static readonly IntPtr NativeMethodInfoPtr_remove_DomainUnload_Public_Virtual_Final_New_rem_Void_EventHandler_0;

		// Token: 0x040016E6 RID: 5862
		private static readonly IntPtr NativeMethodInfoPtr_add_ProcessExit_Public_Virtual_Final_New_add_Void_EventHandler_0;

		// Token: 0x040016E7 RID: 5863
		private static readonly IntPtr NativeMethodInfoPtr_remove_ProcessExit_Public_Virtual_Final_New_rem_Void_EventHandler_0;

		// Token: 0x040016E8 RID: 5864
		private static readonly IntPtr NativeMethodInfoPtr_add_UnhandledException_Public_Virtual_Final_New_add_Void_UnhandledExceptionEventHandler_0;

		// Token: 0x040016E9 RID: 5865
		private static readonly IntPtr NativeMethodInfoPtr_remove_UnhandledException_Public_Virtual_Final_New_rem_Void_UnhandledExceptionEventHandler_0;

		// Token: 0x040016EA RID: 5866
		private static readonly IntPtr NativeMethodInfoPtr_get_IsHomogenous_Public_get_Boolean_0;

		// Token: 0x040016EB RID: 5867
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFullyTrusted_Public_get_Boolean_0;
	}
}
