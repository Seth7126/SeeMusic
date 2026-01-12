using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Timers
{
	// Token: 0x020000D9 RID: 217
	public class ElapsedEventArgs : EventArgs
	{
		// Token: 0x06000958 RID: 2392 RVA: 0x00031090 File Offset: 0x0002F290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 570442, XrefRangeEnd = 570446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ElapsedEventArgs(DateTime time)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ElapsedEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElapsedEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000310F0 File Offset: 0x0002F2F0
		// Note: this type is marked as 'beforefieldinit'.
		static ElapsedEventArgs()
		{
			Il2CppClassPointerStore<ElapsedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Timers", "ElapsedEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ElapsedEventArgs>.NativeClassPtr);
			ElapsedEventArgs.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElapsedEventArgs>.NativeClassPtr, "time");
			ElapsedEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElapsedEventArgs>.NativeClassPtr, 100664431);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00031148 File Offset: 0x0002F348
		public ElapsedEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00031154 File Offset: 0x0002F354
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x0003117C File Offset: 0x0002F37C
		public unsafe DateTime time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElapsedEventArgs.NativeFieldInfoPtr_time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElapsedEventArgs.NativeFieldInfoPtr_time)) = value;
			}
		}

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeFieldInfoPtr_time;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DateTime_0;
	}
}
