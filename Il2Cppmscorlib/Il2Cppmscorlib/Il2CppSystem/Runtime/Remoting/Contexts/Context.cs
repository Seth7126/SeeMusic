using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.Remoting.Activation;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x0200044D RID: 1101
	public class Context : Object
	{
		// Token: 0x060035DD RID: 13789 RVA: 0x0012CF2C File Offset: 0x0012B12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322288, XrefRangeEnd = 1322289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterContext(Context ctx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_RegisterContext_Private_Static_Void_Context_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x0012CF78 File Offset: 0x0012B178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322289, XrefRangeEnd = 1322290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseContext(Context ctx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_ReleaseContext_Private_Static_Void_Context_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x0012CFC4 File Offset: 0x0012B1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322290, XrefRangeEnd = 1322298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Context()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Context>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x0012D010 File Offset: 0x0012B210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322298, XrefRangeEnd = 1322305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Context.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x0012D060 File Offset: 0x0012B260
		public unsafe static Context DefaultContext
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1294934, RefRangeEnd = 1294952, XrefRangeStart = 1294934, XrefRangeEnd = 1294952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_get_DefaultContext_Public_Static_get_Context_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060035E2 RID: 13794 RVA: 0x0012D0A8 File Offset: 0x0012B2A8
		public unsafe virtual int ContextID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Context.NativeMethodInfoPtr_get_ContextID_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060035E3 RID: 13795 RVA: 0x0012D104 File Offset: 0x0012B304
		public unsafe virtual Il2CppReferenceArray<IContextProperty> ContextProperties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322305, XrefRangeEnd = 1322311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Context.NativeMethodInfoPtr_get_ContextProperties_Public_Virtual_New_get_Il2CppReferenceArray_1_IContextProperty_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IContextProperty>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060035E4 RID: 13796 RVA: 0x0012D168 File Offset: 0x0012B368
		public unsafe bool IsDefaultContext
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_get_IsDefaultContext_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x0012D1B8 File Offset: 0x0012B3B8
		public unsafe bool NeedsContextSink
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322311, XrefRangeEnd = 1322317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_get_NeedsContextSink_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060035E6 RID: 13798 RVA: 0x0012D208 File Offset: 0x0012B408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322317, XrefRangeEnd = 1322354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RegisterDynamicProperty(IDynamicProperty prop, ContextBoundObject obj, Context ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_RegisterDynamicProperty_Public_Static_Boolean_IDynamicProperty_ContextBoundObject_Context_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060035E7 RID: 13799 RVA: 0x0012D290 File Offset: 0x0012B490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322354, XrefRangeEnd = 1322400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnregisterDynamicProperty(string name, ContextBoundObject obj, Context ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_UnregisterDynamicProperty_Public_Static_Boolean_String_ContextBoundObject_Context_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060035E8 RID: 13800 RVA: 0x0012D318 File Offset: 0x0012B518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322400, XrefRangeEnd = 1322417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicPropertyCollection GetDynamicPropertyCollection(ContextBoundObject obj, Context ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_GetDynamicPropertyCollection_Private_Static_DynamicPropertyCollection_ContextBoundObject_Context_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicPropertyCollection>(intPtr3) : null;
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x0012D390 File Offset: 0x0012B590
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1322427, RefRangeEnd = 1322437, XrefRangeStart = 1322417, XrefRangeEnd = 1322427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyGlobalDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(req_msg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref client_site;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref async;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_NotifyGlobalDynamicSinks_Internal_Static_Void_Boolean_IMessage_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060035EA RID: 13802 RVA: 0x0012D414 File Offset: 0x0012B614
		public unsafe static bool HasGlobalDynamicSinks
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1322441, RefRangeEnd = 1322443, XrefRangeStart = 1322437, XrefRangeEnd = 1322441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_get_HasGlobalDynamicSinks_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x0012D458 File Offset: 0x0012B658
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1322444, RefRangeEnd = 1322446, XrefRangeStart = 1322443, XrefRangeEnd = 1322444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(req_msg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref client_site;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref async;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_NotifyDynamicSinks_Internal_Void_Boolean_IMessage_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060035EC RID: 13804 RVA: 0x0012D4EC File Offset: 0x0012B6EC
		public unsafe bool HasDynamicSinks
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_get_HasDynamicSinks_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x0012D53C File Offset: 0x0012B73C
		public unsafe bool HasExitSinks
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1322450, RefRangeEnd = 1322451, XrefRangeStart = 1322446, XrefRangeEnd = 1322450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_get_HasExitSinks_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x0012D58C File Offset: 0x0012B78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322451, XrefRangeEnd = 1322465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IContextProperty GetProperty(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Context.NativeMethodInfoPtr_GetProperty_Public_Virtual_New_IContextProperty_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContextProperty>(intPtr3) : null;
			}
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x0012D604 File Offset: 0x0012B804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322465, XrefRangeEnd = 1322494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetProperty(IContextProperty prop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Context.NativeMethodInfoPtr_SetProperty_Public_Virtual_New_Void_IContextProperty_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x0012D668 File Offset: 0x0012B868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322494, XrefRangeEnd = 1322512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Freeze()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Context.NativeMethodInfoPtr_Freeze_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x0012D6B8 File Offset: 0x0012B8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322512, XrefRangeEnd = 1322516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Context.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x0012D710 File Offset: 0x0012B910
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1322543, RefRangeEnd = 1322545, XrefRangeStart = 1322516, XrefRangeEnd = 1322543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMessageSink GetServerContextSinkChain()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_GetServerContextSinkChain_Internal_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x0012D768 File Offset: 0x0012B968
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1322571, RefRangeEnd = 1322575, XrefRangeStart = 1322545, XrefRangeEnd = 1322571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMessageSink GetClientContextSinkChain()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_GetClientContextSinkChain_Internal_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x0012D7C0 File Offset: 0x0012B9C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1322597, RefRangeEnd = 1322603, XrefRangeStart = 1322575, XrefRangeEnd = 1322597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMessageSink CreateServerObjectSinkChain(MarshalByRefObject obj, bool forceInternalExecute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceInternalExecute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_CreateServerObjectSinkChain_Internal_IMessageSink_MarshalByRefObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x0012D840 File Offset: 0x0012BA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322603, XrefRangeEnd = 1322626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMessageSink CreateEnvoySink(MarshalByRefObject serverObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serverObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_CreateEnvoySink_Internal_IMessageSink_MarshalByRefObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
			}
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x0012D8B0 File Offset: 0x0012BAB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322626, XrefRangeEnd = 1322627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Context SwitchToContext(Context newContext)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newContext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_SwitchToContext_Internal_Static_Context_Context_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
			}
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x0012D910 File Offset: 0x0012BB10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1322696, RefRangeEnd = 1322697, XrefRangeStart = 1322627, XrefRangeEnd = 1322696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Context CreateNewContext(IConstructionCallMessage msg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_CreateNewContext_Internal_Static_Context_IConstructionCallMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
			}
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x0012D970 File Offset: 0x0012BB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322697, XrefRangeEnd = 1322711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoCallBack(CrossContextDelegate deleg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(deleg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_DoCallBack_Public_Void_CrossContextDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060035F9 RID: 13817 RVA: 0x0012D9CC File Offset: 0x0012BBCC
		public unsafe LocalDataStore MyLocalStore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1322728, RefRangeEnd = 1322730, XrefRangeStart = 1322711, XrefRangeEnd = 1322728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_get_MyLocalStore_Private_get_LocalDataStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStore>(intPtr3) : null;
			}
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x0012DA24 File Offset: 0x0012BC24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322730, XrefRangeEnd = 1322736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LocalDataStoreSlot AllocateDataSlot()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_AllocateDataSlot_Public_Static_LocalDataStoreSlot_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreSlot>(intPtr3) : null;
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x0012DA6C File Offset: 0x0012BC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322736, XrefRangeEnd = 1322742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LocalDataStoreSlot AllocateNamedDataSlot(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_AllocateNamedDataSlot_Public_Static_LocalDataStoreSlot_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreSlot>(intPtr3) : null;
			}
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x0012DACC File Offset: 0x0012BCCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322742, XrefRangeEnd = 1322748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeNamedDataSlot(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_FreeNamedDataSlot_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x0012DB18 File Offset: 0x0012BD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322748, XrefRangeEnd = 1322754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LocalDataStoreSlot GetNamedDataSlot(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_GetNamedDataSlot_Public_Static_LocalDataStoreSlot_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreSlot>(intPtr3) : null;
			}
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x0012DB78 File Offset: 0x0012BD78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322754, XrefRangeEnd = 1322758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetData(LocalDataStoreSlot slot)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_GetData_Public_Static_Object_LocalDataStoreSlot_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x0012DBD8 File Offset: 0x0012BDD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322758, XrefRangeEnd = 1322762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetData(LocalDataStoreSlot slot, Object data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Context.NativeMethodInfoPtr_SetData_Public_Static_Void_LocalDataStoreSlot_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x0012DC3C File Offset: 0x0012BE3C
		// Note: this type is marked as 'beforefieldinit'.
		static Context()
		{
			Il2CppClassPointerStore<Context>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "Context");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Context>.NativeClassPtr);
			Context.NativeFieldInfoPtr_domain_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "domain_id");
			Context.NativeFieldInfoPtr_context_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "context_id");
			Context.NativeFieldInfoPtr_static_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "static_data");
			Context.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "data");
			Context.NativeFieldInfoPtr_local_slots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "local_slots");
			Context.NativeFieldInfoPtr_default_server_context_sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "default_server_context_sink");
			Context.NativeFieldInfoPtr_server_context_sink_chain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "server_context_sink_chain");
			Context.NativeFieldInfoPtr_client_context_sink_chain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "client_context_sink_chain");
			Context.NativeFieldInfoPtr_context_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "context_properties");
			Context.NativeFieldInfoPtr_global_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "global_count");
			Context.NativeFieldInfoPtr__localDataStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "_localDataStore");
			Context.NativeFieldInfoPtr__localDataStoreMgr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "_localDataStoreMgr");
			Context.NativeFieldInfoPtr_global_dynamic_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "global_dynamic_properties");
			Context.NativeFieldInfoPtr_context_dynamic_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "context_dynamic_properties");
			Context.NativeFieldInfoPtr_callback_object = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Context>.NativeClassPtr, "callback_object");
			Context.NativeMethodInfoPtr_RegisterContext_Private_Static_Void_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670855);
			Context.NativeMethodInfoPtr_ReleaseContext_Private_Static_Void_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670856);
			Context.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670857);
			Context.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670858);
			Context.NativeMethodInfoPtr_get_DefaultContext_Public_Static_get_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670859);
			Context.NativeMethodInfoPtr_get_ContextID_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670860);
			Context.NativeMethodInfoPtr_get_ContextProperties_Public_Virtual_New_get_Il2CppReferenceArray_1_IContextProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670861);
			Context.NativeMethodInfoPtr_get_IsDefaultContext_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670862);
			Context.NativeMethodInfoPtr_get_NeedsContextSink_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670863);
			Context.NativeMethodInfoPtr_RegisterDynamicProperty_Public_Static_Boolean_IDynamicProperty_ContextBoundObject_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670864);
			Context.NativeMethodInfoPtr_UnregisterDynamicProperty_Public_Static_Boolean_String_ContextBoundObject_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670865);
			Context.NativeMethodInfoPtr_GetDynamicPropertyCollection_Private_Static_DynamicPropertyCollection_ContextBoundObject_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670866);
			Context.NativeMethodInfoPtr_NotifyGlobalDynamicSinks_Internal_Static_Void_Boolean_IMessage_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670867);
			Context.NativeMethodInfoPtr_get_HasGlobalDynamicSinks_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670868);
			Context.NativeMethodInfoPtr_NotifyDynamicSinks_Internal_Void_Boolean_IMessage_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670869);
			Context.NativeMethodInfoPtr_get_HasDynamicSinks_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670870);
			Context.NativeMethodInfoPtr_get_HasExitSinks_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670871);
			Context.NativeMethodInfoPtr_GetProperty_Public_Virtual_New_IContextProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670872);
			Context.NativeMethodInfoPtr_SetProperty_Public_Virtual_New_Void_IContextProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670873);
			Context.NativeMethodInfoPtr_Freeze_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670874);
			Context.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670875);
			Context.NativeMethodInfoPtr_GetServerContextSinkChain_Internal_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670876);
			Context.NativeMethodInfoPtr_GetClientContextSinkChain_Internal_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670877);
			Context.NativeMethodInfoPtr_CreateServerObjectSinkChain_Internal_IMessageSink_MarshalByRefObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670878);
			Context.NativeMethodInfoPtr_CreateEnvoySink_Internal_IMessageSink_MarshalByRefObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670879);
			Context.NativeMethodInfoPtr_SwitchToContext_Internal_Static_Context_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670880);
			Context.NativeMethodInfoPtr_CreateNewContext_Internal_Static_Context_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670881);
			Context.NativeMethodInfoPtr_DoCallBack_Public_Void_CrossContextDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670882);
			Context.NativeMethodInfoPtr_get_MyLocalStore_Private_get_LocalDataStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670883);
			Context.NativeMethodInfoPtr_AllocateDataSlot_Public_Static_LocalDataStoreSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670884);
			Context.NativeMethodInfoPtr_AllocateNamedDataSlot_Public_Static_LocalDataStoreSlot_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670885);
			Context.NativeMethodInfoPtr_FreeNamedDataSlot_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670886);
			Context.NativeMethodInfoPtr_GetNamedDataSlot_Public_Static_LocalDataStoreSlot_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670887);
			Context.NativeMethodInfoPtr_GetData_Public_Static_Object_LocalDataStoreSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670888);
			Context.NativeMethodInfoPtr_SetData_Public_Static_Void_LocalDataStoreSlot_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Context>.NativeClassPtr, 100670889);
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x0000215C File Offset: 0x0000035C
		public Context(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06003602 RID: 13826 RVA: 0x0012E054 File Offset: 0x0012C254
		// (set) Token: 0x06003603 RID: 13827 RVA: 0x0012E07C File Offset: 0x0012C27C
		public unsafe int domain_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_domain_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_domain_id)) = value;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06003604 RID: 13828 RVA: 0x0012E0A0 File Offset: 0x0012C2A0
		// (set) Token: 0x06003605 RID: 13829 RVA: 0x0012E0C8 File Offset: 0x0012C2C8
		public unsafe int context_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_context_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_context_id)) = value;
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06003606 RID: 13830 RVA: 0x0012E0EC File Offset: 0x0012C2EC
		// (set) Token: 0x06003607 RID: 13831 RVA: 0x0012E114 File Offset: 0x0012C314
		public unsafe UIntPtr static_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_static_data);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_static_data)) = value;
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06003608 RID: 13832 RVA: 0x0012E138 File Offset: 0x0012C338
		// (set) Token: 0x06003609 RID: 13833 RVA: 0x0012E160 File Offset: 0x0012C360
		public unsafe UIntPtr data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_data);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_data)) = value;
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x0600360A RID: 13834 RVA: 0x0012E184 File Offset: 0x0012C384
		// (set) Token: 0x0600360B RID: 13835 RVA: 0x0012E1AF File Offset: 0x0012C3AF
		public unsafe static Il2CppReferenceArray<Object> local_slots
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Context.NativeFieldInfoPtr_local_slots, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Context.NativeFieldInfoPtr_local_slots, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x0600360C RID: 13836 RVA: 0x0012E1C4 File Offset: 0x0012C3C4
		// (set) Token: 0x0600360D RID: 13837 RVA: 0x0012E1EF File Offset: 0x0012C3EF
		public unsafe static IMessageSink default_server_context_sink
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Context.NativeFieldInfoPtr_default_server_context_sink, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Context.NativeFieldInfoPtr_default_server_context_sink, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x0600360E RID: 13838 RVA: 0x0012E204 File Offset: 0x0012C404
		// (set) Token: 0x0600360F RID: 13839 RVA: 0x0012E238 File Offset: 0x0012C438
		public unsafe IMessageSink server_context_sink_chain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_server_context_sink_chain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_server_context_sink_chain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x0012E260 File Offset: 0x0012C460
		// (set) Token: 0x06003611 RID: 13841 RVA: 0x0012E294 File Offset: 0x0012C494
		public unsafe IMessageSink client_context_sink_chain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_client_context_sink_chain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_client_context_sink_chain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x0012E2BC File Offset: 0x0012C4BC
		// (set) Token: 0x06003613 RID: 13843 RVA: 0x0012E2F0 File Offset: 0x0012C4F0
		public unsafe List<IContextProperty> context_properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_context_properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IContextProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_context_properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x0012E318 File Offset: 0x0012C518
		// (set) Token: 0x06003615 RID: 13845 RVA: 0x0012E336 File Offset: 0x0012C536
		public unsafe static int global_count
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Context.NativeFieldInfoPtr_global_count, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Context.NativeFieldInfoPtr_global_count, (void*)(&value));
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x0012E348 File Offset: 0x0012C548
		// (set) Token: 0x06003617 RID: 13847 RVA: 0x0012E37C File Offset: 0x0012C57C
		public unsafe LocalDataStoreHolder _localDataStore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr__localDataStore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalDataStoreHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr__localDataStore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06003618 RID: 13848 RVA: 0x0012E3A4 File Offset: 0x0012C5A4
		// (set) Token: 0x06003619 RID: 13849 RVA: 0x0012E3CF File Offset: 0x0012C5CF
		public unsafe static LocalDataStoreMgr _localDataStoreMgr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Context.NativeFieldInfoPtr__localDataStoreMgr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalDataStoreMgr>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Context.NativeFieldInfoPtr__localDataStoreMgr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x0600361A RID: 13850 RVA: 0x0012E3E4 File Offset: 0x0012C5E4
		// (set) Token: 0x0600361B RID: 13851 RVA: 0x0012E40F File Offset: 0x0012C60F
		public unsafe static DynamicPropertyCollection global_dynamic_properties
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Context.NativeFieldInfoPtr_global_dynamic_properties, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicPropertyCollection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Context.NativeFieldInfoPtr_global_dynamic_properties, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x0600361C RID: 13852 RVA: 0x0012E424 File Offset: 0x0012C624
		// (set) Token: 0x0600361D RID: 13853 RVA: 0x0012E458 File Offset: 0x0012C658
		public unsafe DynamicPropertyCollection context_dynamic_properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_context_dynamic_properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicPropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_context_dynamic_properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x0600361E RID: 13854 RVA: 0x0012E480 File Offset: 0x0012C680
		// (set) Token: 0x0600361F RID: 13855 RVA: 0x0012E4B4 File Offset: 0x0012C6B4
		public unsafe ContextCallbackObject callback_object
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_callback_object);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallbackObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Context.NativeFieldInfoPtr_callback_object), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002ED7 RID: 11991
		private static readonly IntPtr NativeFieldInfoPtr_domain_id;

		// Token: 0x04002ED8 RID: 11992
		private static readonly IntPtr NativeFieldInfoPtr_context_id;

		// Token: 0x04002ED9 RID: 11993
		private static readonly IntPtr NativeFieldInfoPtr_static_data;

		// Token: 0x04002EDA RID: 11994
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04002EDB RID: 11995
		private static readonly IntPtr NativeFieldInfoPtr_local_slots;

		// Token: 0x04002EDC RID: 11996
		private static readonly IntPtr NativeFieldInfoPtr_default_server_context_sink;

		// Token: 0x04002EDD RID: 11997
		private static readonly IntPtr NativeFieldInfoPtr_server_context_sink_chain;

		// Token: 0x04002EDE RID: 11998
		private static readonly IntPtr NativeFieldInfoPtr_client_context_sink_chain;

		// Token: 0x04002EDF RID: 11999
		private static readonly IntPtr NativeFieldInfoPtr_context_properties;

		// Token: 0x04002EE0 RID: 12000
		private static readonly IntPtr NativeFieldInfoPtr_global_count;

		// Token: 0x04002EE1 RID: 12001
		private static readonly IntPtr NativeFieldInfoPtr__localDataStore;

		// Token: 0x04002EE2 RID: 12002
		private static readonly IntPtr NativeFieldInfoPtr__localDataStoreMgr;

		// Token: 0x04002EE3 RID: 12003
		private static readonly IntPtr NativeFieldInfoPtr_global_dynamic_properties;

		// Token: 0x04002EE4 RID: 12004
		private static readonly IntPtr NativeFieldInfoPtr_context_dynamic_properties;

		// Token: 0x04002EE5 RID: 12005
		private static readonly IntPtr NativeFieldInfoPtr_callback_object;

		// Token: 0x04002EE6 RID: 12006
		private static readonly IntPtr NativeMethodInfoPtr_RegisterContext_Private_Static_Void_Context_0;

		// Token: 0x04002EE7 RID: 12007
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseContext_Private_Static_Void_Context_0;

		// Token: 0x04002EE8 RID: 12008
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002EE9 RID: 12009
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04002EEA RID: 12010
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultContext_Public_Static_get_Context_0;

		// Token: 0x04002EEB RID: 12011
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextID_Public_Virtual_New_get_Int32_0;

		// Token: 0x04002EEC RID: 12012
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextProperties_Public_Virtual_New_get_Il2CppReferenceArray_1_IContextProperty_0;

		// Token: 0x04002EED RID: 12013
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDefaultContext_Internal_get_Boolean_0;

		// Token: 0x04002EEE RID: 12014
		private static readonly IntPtr NativeMethodInfoPtr_get_NeedsContextSink_Internal_get_Boolean_0;

		// Token: 0x04002EEF RID: 12015
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDynamicProperty_Public_Static_Boolean_IDynamicProperty_ContextBoundObject_Context_0;

		// Token: 0x04002EF0 RID: 12016
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterDynamicProperty_Public_Static_Boolean_String_ContextBoundObject_Context_0;

		// Token: 0x04002EF1 RID: 12017
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicPropertyCollection_Private_Static_DynamicPropertyCollection_ContextBoundObject_Context_0;

		// Token: 0x04002EF2 RID: 12018
		private static readonly IntPtr NativeMethodInfoPtr_NotifyGlobalDynamicSinks_Internal_Static_Void_Boolean_IMessage_Boolean_Boolean_0;

		// Token: 0x04002EF3 RID: 12019
		private static readonly IntPtr NativeMethodInfoPtr_get_HasGlobalDynamicSinks_Internal_Static_get_Boolean_0;

		// Token: 0x04002EF4 RID: 12020
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDynamicSinks_Internal_Void_Boolean_IMessage_Boolean_Boolean_0;

		// Token: 0x04002EF5 RID: 12021
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDynamicSinks_Internal_get_Boolean_0;

		// Token: 0x04002EF6 RID: 12022
		private static readonly IntPtr NativeMethodInfoPtr_get_HasExitSinks_Internal_get_Boolean_0;

		// Token: 0x04002EF7 RID: 12023
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Public_Virtual_New_IContextProperty_String_0;

		// Token: 0x04002EF8 RID: 12024
		private static readonly IntPtr NativeMethodInfoPtr_SetProperty_Public_Virtual_New_Void_IContextProperty_0;

		// Token: 0x04002EF9 RID: 12025
		private static readonly IntPtr NativeMethodInfoPtr_Freeze_Public_Virtual_New_Void_0;

		// Token: 0x04002EFA RID: 12026
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04002EFB RID: 12027
		private static readonly IntPtr NativeMethodInfoPtr_GetServerContextSinkChain_Internal_IMessageSink_0;

		// Token: 0x04002EFC RID: 12028
		private static readonly IntPtr NativeMethodInfoPtr_GetClientContextSinkChain_Internal_IMessageSink_0;

		// Token: 0x04002EFD RID: 12029
		private static readonly IntPtr NativeMethodInfoPtr_CreateServerObjectSinkChain_Internal_IMessageSink_MarshalByRefObject_Boolean_0;

		// Token: 0x04002EFE RID: 12030
		private static readonly IntPtr NativeMethodInfoPtr_CreateEnvoySink_Internal_IMessageSink_MarshalByRefObject_0;

		// Token: 0x04002EFF RID: 12031
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToContext_Internal_Static_Context_Context_0;

		// Token: 0x04002F00 RID: 12032
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewContext_Internal_Static_Context_IConstructionCallMessage_0;

		// Token: 0x04002F01 RID: 12033
		private static readonly IntPtr NativeMethodInfoPtr_DoCallBack_Public_Void_CrossContextDelegate_0;

		// Token: 0x04002F02 RID: 12034
		private static readonly IntPtr NativeMethodInfoPtr_get_MyLocalStore_Private_get_LocalDataStore_0;

		// Token: 0x04002F03 RID: 12035
		private static readonly IntPtr NativeMethodInfoPtr_AllocateDataSlot_Public_Static_LocalDataStoreSlot_0;

		// Token: 0x04002F04 RID: 12036
		private static readonly IntPtr NativeMethodInfoPtr_AllocateNamedDataSlot_Public_Static_LocalDataStoreSlot_String_0;

		// Token: 0x04002F05 RID: 12037
		private static readonly IntPtr NativeMethodInfoPtr_FreeNamedDataSlot_Public_Static_Void_String_0;

		// Token: 0x04002F06 RID: 12038
		private static readonly IntPtr NativeMethodInfoPtr_GetNamedDataSlot_Public_Static_LocalDataStoreSlot_String_0;

		// Token: 0x04002F07 RID: 12039
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_Static_Object_LocalDataStoreSlot_0;

		// Token: 0x04002F08 RID: 12040
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Static_Void_LocalDataStoreSlot_Object_0;
	}
}
