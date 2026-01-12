using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x020004A4 RID: 1188
	public class RemotingSurrogateSelector : Object
	{
		// Token: 0x060039A7 RID: 14759 RVA: 0x0013EFF8 File Offset: 0x0013D1F8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RemotingSurrogateSelector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingSurrogateSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x0013F044 File Offset: 0x0013D244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326444, XrefRangeEnd = 1326451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector ssout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RemotingSurrogateSelector.NativeMethodInfoPtr_GetSurrogate_Public_Virtual_New_ISerializationSurrogate_Type_StreamingContext_byref_ISurrogateSelector_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ssout = ((intPtr4 == 0) ? null : new ISurrogateSelector(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ISerializationSurrogate>(intPtr5) : null;
		}

		// Token: 0x060039A9 RID: 14761 RVA: 0x0013F108 File Offset: 0x0013D308
		// Note: this type is marked as 'beforefieldinit'.
		static RemotingSurrogateSelector()
		{
			Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "RemotingSurrogateSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr);
			RemotingSurrogateSelector.NativeFieldInfoPtr_s_cachedTypeObjRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr, "s_cachedTypeObjRef");
			RemotingSurrogateSelector.NativeFieldInfoPtr__objRefSurrogate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr, "_objRefSurrogate");
			RemotingSurrogateSelector.NativeFieldInfoPtr__objRemotingSurrogate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr, "_objRemotingSurrogate");
			RemotingSurrogateSelector.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr, "_next");
			RemotingSurrogateSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr, 100671296);
			RemotingSurrogateSelector.NativeMethodInfoPtr_GetSurrogate_Public_Virtual_New_ISerializationSurrogate_Type_StreamingContext_byref_ISurrogateSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingSurrogateSelector>.NativeClassPtr, 100671297);
		}

		// Token: 0x060039AA RID: 14762 RVA: 0x0000215C File Offset: 0x0000035C
		public RemotingSurrogateSelector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x060039AB RID: 14763 RVA: 0x0013F1B0 File Offset: 0x0013D3B0
		// (set) Token: 0x060039AC RID: 14764 RVA: 0x0013F1DB File Offset: 0x0013D3DB
		public unsafe static Type s_cachedTypeObjRef
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingSurrogateSelector.NativeFieldInfoPtr_s_cachedTypeObjRef, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingSurrogateSelector.NativeFieldInfoPtr_s_cachedTypeObjRef, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x060039AD RID: 14765 RVA: 0x0013F1F0 File Offset: 0x0013D3F0
		// (set) Token: 0x060039AE RID: 14766 RVA: 0x0013F21B File Offset: 0x0013D41B
		public unsafe static ObjRefSurrogate _objRefSurrogate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingSurrogateSelector.NativeFieldInfoPtr__objRefSurrogate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjRefSurrogate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingSurrogateSelector.NativeFieldInfoPtr__objRefSurrogate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x060039AF RID: 14767 RVA: 0x0013F230 File Offset: 0x0013D430
		// (set) Token: 0x060039B0 RID: 14768 RVA: 0x0013F25B File Offset: 0x0013D45B
		public unsafe static RemotingSurrogate _objRemotingSurrogate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingSurrogateSelector.NativeFieldInfoPtr__objRemotingSurrogate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RemotingSurrogate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingSurrogateSelector.NativeFieldInfoPtr__objRemotingSurrogate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x060039B1 RID: 14769 RVA: 0x0013F270 File Offset: 0x0013D470
		// (set) Token: 0x060039B2 RID: 14770 RVA: 0x0013F2A4 File Offset: 0x0013D4A4
		public unsafe ISurrogateSelector _next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingSurrogateSelector.NativeFieldInfoPtr__next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISurrogateSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingSurrogateSelector.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003143 RID: 12611
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedTypeObjRef;

		// Token: 0x04003144 RID: 12612
		private static readonly IntPtr NativeFieldInfoPtr__objRefSurrogate;

		// Token: 0x04003145 RID: 12613
		private static readonly IntPtr NativeFieldInfoPtr__objRemotingSurrogate;

		// Token: 0x04003146 RID: 12614
		private static readonly IntPtr NativeFieldInfoPtr__next;

		// Token: 0x04003147 RID: 12615
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003148 RID: 12616
		private static readonly IntPtr NativeMethodInfoPtr_GetSurrogate_Public_Virtual_New_ISerializationSurrogate_Type_StreamingContext_byref_ISurrogateSelector_0;
	}
}
