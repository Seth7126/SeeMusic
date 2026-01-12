using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000423 RID: 1059
	[Serializable]
	public class EnvoyInfo : Object
	{
		// Token: 0x0600337F RID: 13183 RVA: 0x00121464 File Offset: 0x0011F664
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnvoyInfo(IMessageSink sinks)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvoyInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvoyInfo.NativeMethodInfoPtr__ctor_Public_Void_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06003380 RID: 13184 RVA: 0x001214C8 File Offset: 0x0011F6C8
		public unsafe virtual IMessageSink EnvoySinks
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvoyInfo.NativeMethodInfoPtr_get_EnvoySinks_Public_Virtual_Final_New_get_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
			}
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x00121520 File Offset: 0x0011F720
		// Note: this type is marked as 'beforefieldinit'.
		static EnvoyInfo()
		{
			Il2CppClassPointerStore<EnvoyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "EnvoyInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvoyInfo>.NativeClassPtr);
			EnvoyInfo.NativeFieldInfoPtr_envoySinks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvoyInfo>.NativeClassPtr, "envoySinks");
			EnvoyInfo.NativeMethodInfoPtr__ctor_Public_Void_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvoyInfo>.NativeClassPtr, 100670565);
			EnvoyInfo.NativeMethodInfoPtr_get_EnvoySinks_Public_Virtual_Final_New_get_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvoyInfo>.NativeClassPtr, 100670566);
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x0000215C File Offset: 0x0000035C
		public EnvoyInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06003383 RID: 13187 RVA: 0x0012158C File Offset: 0x0011F78C
		// (set) Token: 0x06003384 RID: 13188 RVA: 0x001215C0 File Offset: 0x0011F7C0
		public unsafe IMessageSink envoySinks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvoyInfo.NativeFieldInfoPtr_envoySinks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvoyInfo.NativeFieldInfoPtr_envoySinks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002D3C RID: 11580
		private static readonly IntPtr NativeFieldInfoPtr_envoySinks;

		// Token: 0x04002D3D RID: 11581
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMessageSink_0;

		// Token: 0x04002D3E RID: 11582
		private static readonly IntPtr NativeMethodInfoPtr_get_EnvoySinks_Public_Virtual_Final_New_get_IMessageSink_0;
	}
}
