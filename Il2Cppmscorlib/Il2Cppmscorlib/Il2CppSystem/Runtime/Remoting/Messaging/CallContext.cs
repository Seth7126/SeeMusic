using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200047A RID: 1146
	[Serializable]
	public sealed class CallContext : Object
	{
		// Token: 0x0600375D RID: 14173 RVA: 0x00133B78 File Offset: 0x00131D78
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallContext()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContext.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x00133BC4 File Offset: 0x00131DC4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object SetCurrentCallContext(LogicalCallContext ctx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContext.NativeMethodInfoPtr_SetCurrentCallContext_Internal_Static_Object_LogicalCallContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x00133C24 File Offset: 0x00131E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324219, XrefRangeEnd = 1324223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LogicalCallContext SetLogicalCallContext(LogicalCallContext callCtx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callCtx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContext.NativeMethodInfoPtr_SetLogicalCallContext_Internal_Static_LogicalCallContext_LogicalCallContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LogicalCallContext>(intPtr3) : null;
			}
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x00133C84 File Offset: 0x00131E84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1324226, RefRangeEnd = 1324229, XrefRangeStart = 1324223, XrefRangeEnd = 1324226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object LogicalGetData(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContext.NativeMethodInfoPtr_LogicalGetData_Public_Static_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x00133CE4 File Offset: 0x00131EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324238, RefRangeEnd = 1324239, XrefRangeStart = 1324229, XrefRangeEnd = 1324238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogicalSetData(string name, Object data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContext.NativeMethodInfoPtr_LogicalSetData_Public_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x00133D48 File Offset: 0x00131F48
		// Note: this type is marked as 'beforefieldinit'.
		static CallContext()
		{
			Il2CppClassPointerStore<CallContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CallContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallContext>.NativeClassPtr);
			CallContext.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContext>.NativeClassPtr, 100671023);
			CallContext.NativeMethodInfoPtr_SetCurrentCallContext_Internal_Static_Object_LogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContext>.NativeClassPtr, 100671024);
			CallContext.NativeMethodInfoPtr_SetLogicalCallContext_Internal_Static_LogicalCallContext_LogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContext>.NativeClassPtr, 100671025);
			CallContext.NativeMethodInfoPtr_LogicalGetData_Public_Static_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContext>.NativeClassPtr, 100671026);
			CallContext.NativeMethodInfoPtr_LogicalSetData_Public_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContext>.NativeClassPtr, 100671027);
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x0000215C File Offset: 0x0000035C
		public CallContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002FBA RID: 12218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04002FBB RID: 12219
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentCallContext_Internal_Static_Object_LogicalCallContext_0;

		// Token: 0x04002FBC RID: 12220
		private static readonly IntPtr NativeMethodInfoPtr_SetLogicalCallContext_Internal_Static_LogicalCallContext_LogicalCallContext_0;

		// Token: 0x04002FBD RID: 12221
		private static readonly IntPtr NativeMethodInfoPtr_LogicalGetData_Public_Static_Object_String_0;

		// Token: 0x04002FBE RID: 12222
		private static readonly IntPtr NativeMethodInfoPtr_LogicalSetData_Public_Static_Void_String_Object_0;
	}
}
