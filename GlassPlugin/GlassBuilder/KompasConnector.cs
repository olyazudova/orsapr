namespace Builder
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.Eventing.Reader;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Threading.Tasks;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Класс связи с КОМПАС-3D через API.
    /// </summary>
    public class KompasConnector
    {
        /// <summary>
        /// Идентификатор COM-приложения КОМПАС-3D.
        /// </summary>
        private const string Kompas3dProgId = "KOMPAS.Application.5";

        /// <summary>
        /// Объект приложения КОМПАС-3D.
        /// </summary>
        private KompasObject _kompas;

        /// <summary>
        /// Документ 3D-модели.
        /// </summary>
        private ksDocument3D _document;

        /// <summary>
        /// Деталь, в которой строится модель.
        /// </summary>
        private ksPart _part;

        /// <summary>
        /// Запускает КОМПАС-3D или подключается к запущенному.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Не удалось открыть КОМПАС-3D.
        /// </exception>
        public void Start()
        {
            if (!IsKompasActive(out var kompas))
            {
                if (!IsKompasOpen(out kompas))
                {
                    throw new ArgumentException(
                        "Не удалось открыть КОМПАС-3D.");
                }
            }

            kompas.Visible = true;
            kompas.ActivateControllerAPI();
            _kompas = kompas;
        }

        /// <summary>
        /// Создает документ 3D-модели (деталь).
        /// </summary>
        /// <returns>Объект документа.</returns>
        public ksDocument3D CreateDocument3D()
        {
            _document = _kompas.Document3D();
            _document.Create();
            _part = (ksPart)_document.GetPart(
                (short)Part_Type.pTop_Part);
            return _document;
        }

        /// <summary>
        /// Возвращает плоскость XOZ по умолчанию.
        /// </summary>
        /// <returns>Интерфейс плоскости XOZ.</returns>
        public ksEntity GetPlaneXoz()
        {
            return (ksEntity)_part.GetDefaultEntity(
                (short)Obj3dType.o3d_planeXOZ);
        }

        /// <summary>
        /// Возвращает плоскость XOY по умолчанию.
        /// </summary>
        /// <returns>Интерфейс плоскости XOY.</returns>
        public ksEntity GetPlaneXoy()
        {
            return (ksEntity)_part.GetDefaultEntity(
                (short)Obj3dType.o3d_planeXOY);
        }

        /// <summary>
        /// Создает новую сущность эскиза.
        /// </summary>
        /// <returns>Интерфейс созданного эскиза.</returns>
        public ksEntity CreateSketchEntity()
        {
            return (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_sketch);
        }

        /// <summary>
        /// Создает новую сущность операции вращения.
        /// </summary>
        /// <returns>Интерфейс созданной операции вращения.</returns>
        public ksEntity CreateRotatedEntity()
        {
            return (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_bossRotated);
        }

        /// <summary>
        /// Создает новую сущность операции выдавливания.
        /// </summary>
        /// <returns>Интерфейс операции выдавливания.</returns>
        public ksEntity CreateExtrusionEntity()
        {
            return (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_bossExtrusion);
        }

        /// <summary>
        /// Проверяет, запущен ли уже КОМПАС-3D.
        /// </summary>
        /// <param name="kompas">Ссылка на объект КОМПАС.</param>
        /// <returns>True, если КОМПАС уже запущен.</returns>
        private bool IsKompasActive(out KompasObject kompas)
        {
            kompas = null;
            try
            {
                kompas = (KompasObject)Marshal.GetActiveObject(
                    Kompas3dProgId);
                return true;
            }
            catch (COMException)
            {
                return false;
            }
        }

        /// <summary>
        /// Запускает новый процесс КОМПАС-3D.
        /// </summary>
        /// <param name="kompas">
        /// Ссылка на созданный объект КОМПАС.
        /// </param>
        /// <returns>True, если удалось запустить процесс.</returns>
        private bool IsKompasOpen(out KompasObject kompas)
        {
            try
            {
                var kompasType = Type.GetTypeFromProgID(
                    Kompas3dProgId);
                kompas = (KompasObject)Activator.CreateInstance(
                    kompasType);
                return true;
            }
            catch (COMException)
            {
                kompas = null;
                return false;
            }
        }

        /// <summary>
        /// Делает текущий документ активным.
        /// </summary>
        public void ActivateDocument()
        {
            if (_document != null)
            {
                _document.SetActive();
            }
        }

        /// <summary>
        /// Закрывает текущий документ 3D-модели без сохранения.
        /// </summary>
        public void CloseDocument3D()
        {
            if (_document == null)
            {
                return;
            }

            _document.close();
            _document = null;
            _part = null;
        }
    }
}
