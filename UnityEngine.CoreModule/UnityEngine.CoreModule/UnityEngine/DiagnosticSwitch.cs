using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000A97 RID: 2711
	public class DiagnosticSwitch
	{
		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060036E0 RID: 14048 RVA: 0x000AFA80 File Offset: 0x000ADC80
		public string name
		{
			get
			{
				IntPtr intPtr = DiagnosticSwitch.get_nameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060036E2 RID: 14050 RVA: 0x000AFB60 File Offset: 0x000ADD60
		public string description
		{
			get
			{
				IntPtr intPtr = DiagnosticSwitch.get_descriptionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060036E3 RID: 14051 RVA: 0x000AFB8C File Offset: 0x000ADD8C
		public string owningModule
		{
			get
			{
				IntPtr intPtr = DiagnosticSwitch.get_owningModuleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060036E4 RID: 14052 RVA: 0x000AFBB6 File Offset: 0x000ADDB6
		public DiagnosticSwitch.Flags flags
		{
			get
			{
				return DiagnosticSwitch.get_flagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060036E5 RID: 14053 RVA: 0x000AFBC8 File Offset: 0x000ADDC8
		// (set) Token: 0x060036E6 RID: 14054 RVA: 0x000AFBD0 File Offset: 0x000ADDD0
		public Object value
		{
			get
			{
				return this.GetScriptingValue();
			}
			set
			{
				this.SetScriptingValue(value, false);
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060036E7 RID: 14055 RVA: 0x000AFBDC File Offset: 0x000ADDDC
		public Object defaultValue
		{
			get
			{
				IntPtr intPtr = DiagnosticSwitch.get_defaultValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060036E8 RID: 14056 RVA: 0x000AFC14 File Offset: 0x000ADE14
		public Object minValue
		{
			get
			{
				IntPtr intPtr = DiagnosticSwitch.get_minValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060036E9 RID: 14057 RVA: 0x000AFC4C File Offset: 0x000ADE4C
		public Object maxValue
		{
			get
			{
				IntPtr intPtr = DiagnosticSwitch.get_maxValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060036EA RID: 14058 RVA: 0x000AFC81 File Offset: 0x000ADE81
		// (set) Token: 0x060036EB RID: 14059 RVA: 0x000AFC89 File Offset: 0x000ADE89
		public Object persistentValue
		{
			get
			{
				return this.GetScriptingPersistentValue();
			}
			set
			{
				this.SetScriptingValue(value, true);
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060036EC RID: 14060 RVA: 0x000AFC94 File Offset: 0x000ADE94
		public EnumInfo enumInfo
		{
			get
			{
				IntPtr intPtr = DiagnosticSwitch.get_enumInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumInfo>(intPtr2) : null;
			}
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x000AFCCC File Offset: 0x000ADECC
		public Object GetScriptingValue()
		{
			IntPtr intPtr = DiagnosticSwitch.GetScriptingValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x000AFD04 File Offset: 0x000ADF04
		public Object GetScriptingPersistentValue()
		{
			IntPtr intPtr = DiagnosticSwitch.GetScriptingPersistentValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x000AFD39 File Offset: 0x000ADF39
		public void SetScriptingValue(Object value, bool setPersistent)
		{
			DiagnosticSwitch.SetScriptingValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value), setPersistent);
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060036F0 RID: 14064 RVA: 0x000AFD58 File Offset: 0x000ADF58
		public bool isSetToDefault
		{
			get
			{
				return Object.Equals(this.persistentValue, this.defaultValue);
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060036F1 RID: 14065 RVA: 0x000AFD6B File Offset: 0x000ADF6B
		public bool needsRestart
		{
			get
			{
				return !Object.Equals(this.value, this.persistentValue);
			}
		}

		// Token: 0x0400245D RID: 9309
		private static readonly DiagnosticSwitch.get_nameDelegate get_nameDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_nameDelegate>("UnityEngine.DiagnosticSwitch::get_name");

		// Token: 0x0400245E RID: 9310
		private static readonly DiagnosticSwitch.get_descriptionDelegate get_descriptionDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_descriptionDelegate>("UnityEngine.DiagnosticSwitch::get_description");

		// Token: 0x0400245F RID: 9311
		private static readonly DiagnosticSwitch.get_owningModuleDelegate get_owningModuleDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_owningModuleDelegate>("UnityEngine.DiagnosticSwitch::get_owningModule");

		// Token: 0x04002460 RID: 9312
		private static readonly DiagnosticSwitch.get_flagsDelegate get_flagsDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_flagsDelegate>("UnityEngine.DiagnosticSwitch::get_flags");

		// Token: 0x04002461 RID: 9313
		private static readonly DiagnosticSwitch.get_defaultValueDelegate get_defaultValueDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_defaultValueDelegate>("UnityEngine.DiagnosticSwitch::get_defaultValue");

		// Token: 0x04002462 RID: 9314
		private static readonly DiagnosticSwitch.get_minValueDelegate get_minValueDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_minValueDelegate>("UnityEngine.DiagnosticSwitch::get_minValue");

		// Token: 0x04002463 RID: 9315
		private static readonly DiagnosticSwitch.get_maxValueDelegate get_maxValueDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_maxValueDelegate>("UnityEngine.DiagnosticSwitch::get_maxValue");

		// Token: 0x04002464 RID: 9316
		private static readonly DiagnosticSwitch.get_enumInfoDelegate get_enumInfoDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.get_enumInfoDelegate>("UnityEngine.DiagnosticSwitch::get_enumInfo");

		// Token: 0x04002465 RID: 9317
		private static readonly DiagnosticSwitch.GetScriptingValueDelegate GetScriptingValueDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.GetScriptingValueDelegate>("UnityEngine.DiagnosticSwitch::GetScriptingValue");

		// Token: 0x04002466 RID: 9318
		private static readonly DiagnosticSwitch.GetScriptingPersistentValueDelegate GetScriptingPersistentValueDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.GetScriptingPersistentValueDelegate>("UnityEngine.DiagnosticSwitch::GetScriptingPersistentValue");

		// Token: 0x04002467 RID: 9319
		private static readonly DiagnosticSwitch.SetScriptingValueDelegate SetScriptingValueDelegateField = IL2CPP.ResolveICall<DiagnosticSwitch.SetScriptingValueDelegate>("UnityEngine.DiagnosticSwitch::SetScriptingValue");

		// Token: 0x02000A98 RID: 2712
		public enum Flags
		{
			// Token: 0x04002469 RID: 9321
			None,
			// Token: 0x0400246A RID: 9322
			CanChangeAfterEngineStart
		}

		// Token: 0x02000A99 RID: 2713
		// (Invoke) Token: 0x060036F3 RID: 14067
		private delegate IntPtr get_nameDelegate(IntPtr @this);

		// Token: 0x02000A9A RID: 2714
		// (Invoke) Token: 0x060036F5 RID: 14069
		private delegate IntPtr get_descriptionDelegate(IntPtr @this);

		// Token: 0x02000A9B RID: 2715
		// (Invoke) Token: 0x060036F7 RID: 14071
		private delegate IntPtr get_owningModuleDelegate(IntPtr @this);

		// Token: 0x02000A9C RID: 2716
		// (Invoke) Token: 0x060036F9 RID: 14073
		private delegate DiagnosticSwitch.Flags get_flagsDelegate(IntPtr @this);

		// Token: 0x02000A9D RID: 2717
		// (Invoke) Token: 0x060036FB RID: 14075
		private delegate IntPtr get_defaultValueDelegate(IntPtr @this);

		// Token: 0x02000A9E RID: 2718
		// (Invoke) Token: 0x060036FD RID: 14077
		private delegate IntPtr get_minValueDelegate(IntPtr @this);

		// Token: 0x02000A9F RID: 2719
		// (Invoke) Token: 0x060036FF RID: 14079
		private delegate IntPtr get_maxValueDelegate(IntPtr @this);

		// Token: 0x02000AA0 RID: 2720
		// (Invoke) Token: 0x06003701 RID: 14081
		private delegate IntPtr get_enumInfoDelegate(IntPtr @this);

		// Token: 0x02000AA1 RID: 2721
		// (Invoke) Token: 0x06003703 RID: 14083
		private delegate IntPtr GetScriptingValueDelegate(IntPtr @this);

		// Token: 0x02000AA2 RID: 2722
		// (Invoke) Token: 0x06003705 RID: 14085
		private delegate IntPtr GetScriptingPersistentValueDelegate(IntPtr @this);

		// Token: 0x02000AA3 RID: 2723
		// (Invoke) Token: 0x06003707 RID: 14087
		private delegate void SetScriptingValueDelegate(IntPtr @this, IntPtr value, bool setPersistent);
	}
}
