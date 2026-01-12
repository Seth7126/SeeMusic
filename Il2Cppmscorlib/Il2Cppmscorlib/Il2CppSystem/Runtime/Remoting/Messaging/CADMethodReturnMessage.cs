using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000488 RID: 1160
	public class CADMethodReturnMessage : CADMessageBase
	{
		// Token: 0x06003828 RID: 14376 RVA: 0x001376F8 File Offset: 0x001358F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324902, RefRangeEnd = 1324903, XrefRangeStart = 1324895, XrefRangeEnd = 1324902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CADMethodReturnMessage Create(IMessage callMsg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callMsg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodReturnMessage.NativeMethodInfoPtr_Create_Internal_Static_CADMethodReturnMessage_IMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CADMethodReturnMessage>(intPtr3) : null;
			}
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x00137758 File Offset: 0x00135958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324967, RefRangeEnd = 1324968, XrefRangeStart = 1324903, XrefRangeEnd = 1324967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CADMethodReturnMessage(IMethodReturnMessage retMsg)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(retMsg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodReturnMessage.NativeMethodInfoPtr__ctor_Internal_Void_IMethodReturnMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x001377BC File Offset: 0x001359BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324991, RefRangeEnd = 1324992, XrefRangeStart = 1324968, XrefRangeEnd = 1324991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayList GetArguments()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodReturnMessage.NativeMethodInfoPtr_GetArguments_Internal_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x00137814 File Offset: 0x00135A14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324893, RefRangeEnd = 1324895, XrefRangeStart = 1324893, XrefRangeEnd = 1324895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetArgs(ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodReturnMessage.NativeMethodInfoPtr_GetArgs_Internal_Il2CppReferenceArray_1_Object_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x00137884 File Offset: 0x00135A84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324993, RefRangeEnd = 1324994, XrefRangeStart = 1324992, XrefRangeEnd = 1324993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetReturnValue(ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodReturnMessage.NativeMethodInfoPtr_GetReturnValue_Internal_Object_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x001378F4 File Offset: 0x00135AF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324996, RefRangeEnd = 1324997, XrefRangeStart = 1324994, XrefRangeEnd = 1324996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception GetException(ArrayList args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodReturnMessage.NativeMethodInfoPtr_GetException_Internal_Exception_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x0600382E RID: 14382 RVA: 0x00137964 File Offset: 0x00135B64
		public unsafe int PropertiesCount
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodReturnMessage.NativeMethodInfoPtr_get_PropertiesCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x001379B4 File Offset: 0x00135BB4
		// Note: this type is marked as 'beforefieldinit'.
		static CADMethodReturnMessage()
		{
			Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CADMethodReturnMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr);
			CADMethodReturnMessage.NativeFieldInfoPtr__returnValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, "_returnValue");
			CADMethodReturnMessage.NativeFieldInfoPtr__exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, "_exception");
			CADMethodReturnMessage.NativeFieldInfoPtr__sig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, "_sig");
			CADMethodReturnMessage.NativeMethodInfoPtr_Create_Internal_Static_CADMethodReturnMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, 100671104);
			CADMethodReturnMessage.NativeMethodInfoPtr__ctor_Internal_Void_IMethodReturnMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, 100671105);
			CADMethodReturnMessage.NativeMethodInfoPtr_GetArguments_Internal_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, 100671106);
			CADMethodReturnMessage.NativeMethodInfoPtr_GetArgs_Internal_Il2CppReferenceArray_1_Object_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, 100671107);
			CADMethodReturnMessage.NativeMethodInfoPtr_GetReturnValue_Internal_Object_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, 100671108);
			CADMethodReturnMessage.NativeMethodInfoPtr_GetException_Internal_Exception_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, 100671109);
			CADMethodReturnMessage.NativeMethodInfoPtr_get_PropertiesCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodReturnMessage>.NativeClassPtr, 100671110);
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x0013769C File Offset: 0x0013589C
		public CADMethodReturnMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06003831 RID: 14385 RVA: 0x00137AAC File Offset: 0x00135CAC
		// (set) Token: 0x06003832 RID: 14386 RVA: 0x00137AE0 File Offset: 0x00135CE0
		public unsafe Object _returnValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodReturnMessage.NativeFieldInfoPtr__returnValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodReturnMessage.NativeFieldInfoPtr__returnValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06003833 RID: 14387 RVA: 0x00137B08 File Offset: 0x00135D08
		// (set) Token: 0x06003834 RID: 14388 RVA: 0x00137B3C File Offset: 0x00135D3C
		public unsafe CADArgHolder _exception
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodReturnMessage.NativeFieldInfoPtr__exception);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CADArgHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodReturnMessage.NativeFieldInfoPtr__exception), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06003835 RID: 14389 RVA: 0x00137B64 File Offset: 0x00135D64
		// (set) Token: 0x06003836 RID: 14390 RVA: 0x00137B98 File Offset: 0x00135D98
		public unsafe Il2CppReferenceArray<Type> _sig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodReturnMessage.NativeFieldInfoPtr__sig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodReturnMessage.NativeFieldInfoPtr__sig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400303D RID: 12349
		private static readonly IntPtr NativeFieldInfoPtr__returnValue;

		// Token: 0x0400303E RID: 12350
		private static readonly IntPtr NativeFieldInfoPtr__exception;

		// Token: 0x0400303F RID: 12351
		private static readonly IntPtr NativeFieldInfoPtr__sig;

		// Token: 0x04003040 RID: 12352
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_CADMethodReturnMessage_IMessage_0;

		// Token: 0x04003041 RID: 12353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IMethodReturnMessage_0;

		// Token: 0x04003042 RID: 12354
		private static readonly IntPtr NativeMethodInfoPtr_GetArguments_Internal_ArrayList_0;

		// Token: 0x04003043 RID: 12355
		private static readonly IntPtr NativeMethodInfoPtr_GetArgs_Internal_Il2CppReferenceArray_1_Object_ArrayList_0;

		// Token: 0x04003044 RID: 12356
		private static readonly IntPtr NativeMethodInfoPtr_GetReturnValue_Internal_Object_ArrayList_0;

		// Token: 0x04003045 RID: 12357
		private static readonly IntPtr NativeMethodInfoPtr_GetException_Internal_Exception_ArrayList_0;

		// Token: 0x04003046 RID: 12358
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertiesCount_Internal_get_Int32_0;
	}
}
