using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x0200020E RID: 526
	public class MonoAsyncCall : Object
	{
		// Token: 0x06001A03 RID: 6659 RVA: 0x0009DFC8 File Offset: 0x0009C1C8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoAsyncCall()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoAsyncCall.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x0009E014 File Offset: 0x0009C214
		// Note: this type is marked as 'beforefieldinit'.
		static MonoAsyncCall()
		{
			Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MonoAsyncCall");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr);
			MonoAsyncCall.NativeFieldInfoPtr_msg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr, "msg");
			MonoAsyncCall.NativeFieldInfoPtr_cb_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr, "cb_method");
			MonoAsyncCall.NativeFieldInfoPtr_cb_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr, "cb_target");
			MonoAsyncCall.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr, "state");
			MonoAsyncCall.NativeFieldInfoPtr_res = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr, "res");
			MonoAsyncCall.NativeFieldInfoPtr_out_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr, "out_args");
			MonoAsyncCall.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoAsyncCall>.NativeClassPtr, 100667361);
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x0000215C File Offset: 0x0000035C
		public MonoAsyncCall(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001A06 RID: 6662 RVA: 0x0009E0D0 File Offset: 0x0009C2D0
		// (set) Token: 0x06001A07 RID: 6663 RVA: 0x0009E104 File Offset: 0x0009C304
		public unsafe Object msg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_msg);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_msg), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x0009E12C File Offset: 0x0009C32C
		// (set) Token: 0x06001A09 RID: 6665 RVA: 0x0009E154 File Offset: 0x0009C354
		public unsafe IntPtr cb_method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_cb_method);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_cb_method)) = value;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001A0A RID: 6666 RVA: 0x0009E178 File Offset: 0x0009C378
		// (set) Token: 0x06001A0B RID: 6667 RVA: 0x0009E1AC File Offset: 0x0009C3AC
		public unsafe Object cb_target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_cb_target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_cb_target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001A0C RID: 6668 RVA: 0x0009E1D4 File Offset: 0x0009C3D4
		// (set) Token: 0x06001A0D RID: 6669 RVA: 0x0009E208 File Offset: 0x0009C408
		public unsafe Object state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001A0E RID: 6670 RVA: 0x0009E230 File Offset: 0x0009C430
		// (set) Token: 0x06001A0F RID: 6671 RVA: 0x0009E264 File Offset: 0x0009C464
		public unsafe Object res
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_res);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_res), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x0009E28C File Offset: 0x0009C48C
		// (set) Token: 0x06001A11 RID: 6673 RVA: 0x0009E2C0 File Offset: 0x0009C4C0
		public unsafe Object out_args
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_out_args);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoAsyncCall.NativeFieldInfoPtr_out_args), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001815 RID: 6165
		private static readonly IntPtr NativeFieldInfoPtr_msg;

		// Token: 0x04001816 RID: 6166
		private static readonly IntPtr NativeFieldInfoPtr_cb_method;

		// Token: 0x04001817 RID: 6167
		private static readonly IntPtr NativeFieldInfoPtr_cb_target;

		// Token: 0x04001818 RID: 6168
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04001819 RID: 6169
		private static readonly IntPtr NativeFieldInfoPtr_res;

		// Token: 0x0400181A RID: 6170
		private static readonly IntPtr NativeFieldInfoPtr_out_args;

		// Token: 0x0400181B RID: 6171
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
