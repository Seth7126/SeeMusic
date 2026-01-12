using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x02000451 RID: 1105
	public class CrossContextChannel : Object
	{
		// Token: 0x06003635 RID: 13877 RVA: 0x0012EAD4 File Offset: 0x0012CCD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1322943, RefRangeEnd = 1322944, XrefRangeStart = 1322903, XrefRangeEnd = 1322943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMessage SyncProcessMessage(IMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextChannel.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x0012EB44 File Offset: 0x0012CD44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322944, XrefRangeEnd = 1322992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replySink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextChannel.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageCtrl>(intPtr3) : null;
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x0012EBCC File Offset: 0x0012CDCC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CrossContextChannel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CrossContextChannel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextChannel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x0012EC18 File Offset: 0x0012CE18
		// Note: this type is marked as 'beforefieldinit'.
		static CrossContextChannel()
		{
			Il2CppClassPointerStore<CrossContextChannel>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "CrossContextChannel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CrossContextChannel>.NativeClassPtr);
			CrossContextChannel.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextChannel>.NativeClassPtr, 100670900);
			CrossContextChannel.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextChannel>.NativeClassPtr, 100670901);
			CrossContextChannel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextChannel>.NativeClassPtr, 100670902);
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x0000215C File Offset: 0x0000035C
		public CrossContextChannel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F15 RID: 12053
		private static readonly IntPtr NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0;

		// Token: 0x04002F16 RID: 12054
		private static readonly IntPtr NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0;

		// Token: 0x04002F17 RID: 12055
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000452 RID: 1106
		public class ContextRestoreSink : Object
		{
			// Token: 0x0600363A RID: 13882 RVA: 0x0012EC84 File Offset: 0x0012CE84
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602317, XrefRangeEnd = 602327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContextRestoreSink(IMessageSink next, Context context, IMessage call)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(next);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextChannel.ContextRestoreSink.NativeMethodInfoPtr__ctor_Public_Void_IMessageSink_Context_IMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600363B RID: 13883 RVA: 0x0012ED18 File Offset: 0x0012CF18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322871, XrefRangeEnd = 1322897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IMessage SyncProcessMessage(IMessage msg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextChannel.ContextRestoreSink.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
				}
			}

			// Token: 0x0600363C RID: 13884 RVA: 0x0012ED88 File Offset: 0x0012CF88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322897, XrefRangeEnd = 1322903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replySink);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextChannel.ContextRestoreSink.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageCtrl>(intPtr3) : null;
			}

			// Token: 0x0600363D RID: 13885 RVA: 0x0012EE10 File Offset: 0x0012D010
			// Note: this type is marked as 'beforefieldinit'.
			static ContextRestoreSink()
			{
				Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CrossContextChannel>.NativeClassPtr, "ContextRestoreSink");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr);
				CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr, "_next");
				CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr, "_context");
				CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__call = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr, "_call");
				CrossContextChannel.ContextRestoreSink.NativeMethodInfoPtr__ctor_Public_Void_IMessageSink_Context_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr, 100670903);
				CrossContextChannel.ContextRestoreSink.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr, 100670904);
				CrossContextChannel.ContextRestoreSink.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextChannel.ContextRestoreSink>.NativeClassPtr, 100670905);
			}

			// Token: 0x0600363E RID: 13886 RVA: 0x0000215C File Offset: 0x0000035C
			public ContextRestoreSink(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C03 RID: 3075
			// (get) Token: 0x0600363F RID: 13887 RVA: 0x0012EEB4 File Offset: 0x0012D0B4
			// (set) Token: 0x06003640 RID: 13888 RVA: 0x0012EEE8 File Offset: 0x0012D0E8
			public unsafe IMessageSink _next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C04 RID: 3076
			// (get) Token: 0x06003641 RID: 13889 RVA: 0x0012EF10 File Offset: 0x0012D110
			// (set) Token: 0x06003642 RID: 13890 RVA: 0x0012EF44 File Offset: 0x0012D144
			public unsafe Context _context
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__context);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Context>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__context), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C05 RID: 3077
			// (get) Token: 0x06003643 RID: 13891 RVA: 0x0012EF6C File Offset: 0x0012D16C
			// (set) Token: 0x06003644 RID: 13892 RVA: 0x0012EFA0 File Offset: 0x0012D1A0
			public unsafe IMessage _call
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__call);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossContextChannel.ContextRestoreSink.NativeFieldInfoPtr__call), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002F18 RID: 12056
			private static readonly IntPtr NativeFieldInfoPtr__next;

			// Token: 0x04002F19 RID: 12057
			private static readonly IntPtr NativeFieldInfoPtr__context;

			// Token: 0x04002F1A RID: 12058
			private static readonly IntPtr NativeFieldInfoPtr__call;

			// Token: 0x04002F1B RID: 12059
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMessageSink_Context_IMessage_0;

			// Token: 0x04002F1C RID: 12060
			private static readonly IntPtr NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0;

			// Token: 0x04002F1D RID: 12061
			private static readonly IntPtr NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0;
		}
	}
}
