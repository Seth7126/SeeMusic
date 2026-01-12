using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Specialized;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Collections.ObjectModel
{
	// Token: 0x02000311 RID: 785
	public static class EventArgsCache : Object
	{
		// Token: 0x06002CFC RID: 11516 RVA: 0x000E1FA0 File Offset: 0x000E01A0
		// Note: this type is marked as 'beforefieldinit'.
		static EventArgsCache()
		{
			Il2CppClassPointerStore<EventArgsCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Collections.ObjectModel", "EventArgsCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventArgsCache>.NativeClassPtr);
			EventArgsCache.NativeFieldInfoPtr_CountPropertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventArgsCache>.NativeClassPtr, "CountPropertyChanged");
			EventArgsCache.NativeFieldInfoPtr_IndexerPropertyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventArgsCache>.NativeClassPtr, "IndexerPropertyChanged");
			EventArgsCache.NativeFieldInfoPtr_ResetCollectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventArgsCache>.NativeClassPtr, "ResetCollectionChanged");
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x0000257C File Offset: 0x0000077C
		public EventArgsCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06002CFE RID: 11518 RVA: 0x000E200C File Offset: 0x000E020C
		// (set) Token: 0x06002CFF RID: 11519 RVA: 0x000E2037 File Offset: 0x000E0237
		public unsafe static PropertyChangedEventArgs CountPropertyChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventArgsCache.NativeFieldInfoPtr_CountPropertyChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventArgsCache.NativeFieldInfoPtr_CountPropertyChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x000E204C File Offset: 0x000E024C
		// (set) Token: 0x06002D01 RID: 11521 RVA: 0x000E2077 File Offset: 0x000E0277
		public unsafe static PropertyChangedEventArgs IndexerPropertyChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventArgsCache.NativeFieldInfoPtr_IndexerPropertyChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventArgsCache.NativeFieldInfoPtr_IndexerPropertyChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x000E208C File Offset: 0x000E028C
		// (set) Token: 0x06002D03 RID: 11523 RVA: 0x000E20B7 File Offset: 0x000E02B7
		public unsafe static NotifyCollectionChangedEventArgs ResetCollectionChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventArgsCache.NativeFieldInfoPtr_ResetCollectionChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NotifyCollectionChangedEventArgs>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventArgsCache.NativeFieldInfoPtr_ResetCollectionChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002313 RID: 8979
		private static readonly IntPtr NativeFieldInfoPtr_CountPropertyChanged;

		// Token: 0x04002314 RID: 8980
		private static readonly IntPtr NativeFieldInfoPtr_IndexerPropertyChanged;

		// Token: 0x04002315 RID: 8981
		private static readonly IntPtr NativeFieldInfoPtr_ResetCollectionChanged;
	}
}
