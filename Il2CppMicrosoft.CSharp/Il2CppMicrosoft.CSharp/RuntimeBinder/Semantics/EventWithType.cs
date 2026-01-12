using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D6 RID: 214
	public sealed class EventWithType : SymWithType
	{
		// Token: 0x06000AC3 RID: 2755 RVA: 0x00040200 File Offset: 0x0003E400
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 975663, RefRangeEnd = 975676, XrefRangeStart = 975663, XrefRangeEnd = 975676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventWithType(EventSymbol @event, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@event);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventWithType.NativeMethodInfoPtr__ctor_Public_Void_EventSymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0004027A File Offset: 0x0003E47A
		// Note: this type is marked as 'beforefieldinit'.
		static EventWithType()
		{
			Il2CppClassPointerStore<EventWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "EventWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventWithType>.NativeClassPtr);
			EventWithType.NativeMethodInfoPtr__ctor_Public_Void_EventSymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventWithType>.NativeClassPtr, 100664830);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0003FF90 File Offset: 0x0003E190
		public EventWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventSymbol_AggregateType_0;
	}
}
