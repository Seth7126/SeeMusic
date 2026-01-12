using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Sanford.Multimedia.Timers
{
	// Token: 0x0200000A RID: 10
	public class TimerStartException : ApplicationException
	{
		// Token: 0x0600008B RID: 139 RVA: 0x0000461C File Offset: 0x0000281C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimerStartException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerStartException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerStartException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000467E File Offset: 0x0000287E
		// Note: this type is marked as 'beforefieldinit'.
		static TimerStartException()
		{
			Il2CppClassPointerStore<TimerStartException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Timers", "TimerStartException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerStartException>.NativeClassPtr);
			TimerStartException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerStartException>.NativeClassPtr, 100663354);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000046B7 File Offset: 0x000028B7
		public TimerStartException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
