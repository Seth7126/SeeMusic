using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004CD RID: 1229
	public sealed class SafeSerializationEventArgs : EventArgs
	{
		// Token: 0x06003BB2 RID: 15282 RVA: 0x0014912C File Offset: 0x0014732C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328270, XrefRangeEnd = 1328283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeSerializationEventArgs(StreamingContext streamingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeSerializationEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x00149194 File Offset: 0x00147394
		public unsafe IList<Object> SerializedStates
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationEventArgs.NativeMethodInfoPtr_get_SerializedStates_Internal_get_IList_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x001491EC File Offset: 0x001473EC
		// Note: this type is marked as 'beforefieldinit'.
		static SafeSerializationEventArgs()
		{
			Il2CppClassPointerStore<SafeSerializationEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SafeSerializationEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeSerializationEventArgs>.NativeClassPtr);
			SafeSerializationEventArgs.NativeFieldInfoPtr_m_streamingContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationEventArgs>.NativeClassPtr, "m_streamingContext");
			SafeSerializationEventArgs.NativeFieldInfoPtr_m_serializedStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationEventArgs>.NativeClassPtr, "m_serializedStates");
			SafeSerializationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationEventArgs>.NativeClassPtr, 100671535);
			SafeSerializationEventArgs.NativeMethodInfoPtr_get_SerializedStates_Internal_get_IList_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationEventArgs>.NativeClassPtr, 100671536);
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x000328E4 File Offset: 0x00030AE4
		public SafeSerializationEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06003BB6 RID: 15286 RVA: 0x0014926C File Offset: 0x0014746C
		// (set) Token: 0x06003BB7 RID: 15287 RVA: 0x0014929E File Offset: 0x0014749E
		public StreamingContext m_streamingContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationEventArgs.NativeFieldInfoPtr_m_streamingContext);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationEventArgs.NativeFieldInfoPtr_m_streamingContext), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06003BB8 RID: 15288 RVA: 0x001492D4 File Offset: 0x001474D4
		// (set) Token: 0x06003BB9 RID: 15289 RVA: 0x00149308 File Offset: 0x00147508
		public unsafe List<Object> m_serializedStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationEventArgs.NativeFieldInfoPtr_m_serializedStates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationEventArgs.NativeFieldInfoPtr_m_serializedStates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003290 RID: 12944
		private static readonly IntPtr NativeFieldInfoPtr_m_streamingContext;

		// Token: 0x04003291 RID: 12945
		private static readonly IntPtr NativeFieldInfoPtr_m_serializedStates;

		// Token: 0x04003292 RID: 12946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_StreamingContext_0;

		// Token: 0x04003293 RID: 12947
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializedStates_Internal_get_IList_1_Object_0;
	}
}
